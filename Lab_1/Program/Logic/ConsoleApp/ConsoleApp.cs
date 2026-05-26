using Program.Models.Common;
using Program.Models.Entities;
using Program.Models.Subjects;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.RegularExpressions;

namespace Program.Logic.ConsoleApp
{
    public partial class ConsoleApp
    {
        private readonly UniversityManger _manager;
        private readonly List<string> _pathNodes = new();

        private readonly List<Lesson> _lessons = new();
        private readonly List<Subject> _allSubjects = SubjectCatalog.AllSubjects;

        public ConsoleApp(UniversityManger manager)
        {
            _manager = manager;
        }
        public enum Scene {Main, Group, Lesson, Teacher, Classroom, Exit}
        public void Start()
        {
            Scene currentScene = Scene.Main;

            while (true)
            {
                try
                {
                    if (currentScene == Scene.Exit) break;
                    currentScene = currentScene switch
                    {
                        Scene.Main => ShowMainMenu(),
                        Scene.Group => ShowGroupMenu(),
                        Scene.Lesson => ShowLessonMenu(),
                        Scene.Teacher => ShowTeacherMenu(),
                        Scene.Classroom => ShowClassroomMenu(),
                        _ => Scene.Exit
                    };
                }
                catch (Exception ex)
                {
                    ShowError($"[Error]: {ex.Message}", ConsoleColor.Red);
                }
            }
        }
        public void ShowScene(string? sceneContext = null)
        {
            var path = GetPath();
            Console.Write("\x1b[3J"); //wait(0);
            Console.Clear();
            Console.WriteLine(path);
            Console.WriteLine(new string('-', path.Length));
            if (sceneContext != null)
                Console.WriteLine(sceneContext);
        }
        private string GetPath()
        {
            if (_pathNodes.Count > 3) return "..." + string.Join(" > ", _pathNodes.TakeLast(2));
            return string.Join(" > ", _pathNodes);
        }
        public void UpdatePath(string node)
        {
            if (_pathNodes.LastOrDefault() == node) return;
            
            int index = _pathNodes.IndexOf(node); //if node doesn't in _pathNodes -> index = -1
            if (index != -1)
            { 
                while (_pathNodes.Count > index + 1) _pathNodes.RemoveAt(_pathNodes.Count - 1);
            }
            else
            {
                _pathNodes.Add(node);
            }
        }
        private string RequestString(string? prompt = null, Predicate<string>? condition = null, string? errorMessage = "Invalid input! Try again.")
        {
            if (prompt != null) Console.WriteLine(prompt);
            while (true)
            {
                Console.Write("> ");
                string line = Console.ReadLine() ?? string.Empty;
                if (condition == null || condition(line)) return line;
                Console.WriteLine(errorMessage);
            }
        }
        private int RequestInt(string? prompt = null, Predicate<int>? condition = null, string? errorMessage = "Invalid input! Try again.")
        {
            if (prompt != null) Console.WriteLine(prompt);
            while (true)
            {
                Console.Write("> ");
                if (int.TryParse(Console.ReadLine(), out int result) && (condition == null || condition(result)))
                    return result;
                Console.WriteLine(errorMessage);
            }
        }
        private bool PromptAddItem(IHasInventory entity)
        {
            if (!entity.Inventory.CanAdd(1))
            {
                ShowMessage("Inventory is full! Press any key to continue...");
                return false;
            }
            var item = GetItemFromEnum<EquipmentType>();
            if (!item.HasValue) return false;

            int remainingSize = entity.MaxCapacity - entity.Inventory.GetItems().Count;
            if (remainingSize == 1)
            {
                entity.Inventory.AddItem(item.Value, 1);
                return false;
            }
            if (remainingSize > 1)
            {
                var amount = RequestInt(
                $"How many items you want to add (up to {remainingSize}):",
                i => i > 0 && i <= remainingSize
                );
                entity.Inventory.AddItem(item.Value, amount);
                if (amount == remainingSize) return false;
            }
            return true;
        }
        private void PromptRemoveItem(IHasInventory entity)
        {
            var ownedItems = entity.Inventory.GetItems();
            var item = GetItemFromEnum(ownedItems);
            if (item.HasValue)
                entity.Inventory.RemoveItem(item.Value);
        }
        private bool PromptAddSubject(Teacher teacher)
        {
            var missingSubjects = GetSubjects(SelectionFilter.Missing, teacher);
            var subject = GetItemFromList(missingSubjects);
            if (subject == null) return false;
            teacher.AddSubject(subject);
            return true;
        }
        private void PromptRemoveSubject(Teacher teacher)
        {
            var ownedSubjects = GetSubjects(SelectionFilter.Owned, teacher);
            var subject = GetItemFromList(ownedSubjects);
            if (subject != null)
                teacher.RemoveSubject(subject);
        }
        private bool ValidateGroupName(string groupName)
        {
            string pattern = @"^[A-Z]{2}-\d{3}$";
            return Regex.IsMatch(groupName, pattern);
        }
        private bool ValidateName(string name)
        {
            string pattern = @"^[A-Z]{1}[a-z]+$";
            return Regex.IsMatch(name, pattern);
        }
        private void ShowList<T>(IEnumerable<T> items, Func<T, string>? displaySelector = null, bool? indexed = true, int? leftPadding = null)
        {
            if (items == null || !items.Any())
            {
                Console.WriteLine("--- Empty ---");
                return;
            }
            displaySelector ??= (item => item?.ToString() ?? "null");

            int index = 1;
            int indexWidth = items.Count().ToString().Length;

            foreach (var item in items)
            {
                string text =
                    indexed == true
                    ? $"{index}. ".PadLeft(indexWidth + 2) + $"{displaySelector(item)}"
                    : displaySelector(item);
                Console.WriteLine(text);
                index++;
            }

            //int index = 1;
            //int indexWidth = items.Count().ToString().Length;
            //int leftPad = items.Count() & 10;
            //foreach (var item in items)
            //{
            //    //string leftPad = new string(' ', leftPadding ?? 0);
            //    string text = indexed == true
            //        ? $"{index}. ".PadLeft(4) + $"{displaySelector(item)}"
            //        : displaySelector(item);
            //    Console.WriteLine(text);
            //    index++;
            //}
        }
        private T GetItemFromList<T>(IEnumerable<T> items, Func<T, string> selector = null, string? message = "Chose an option:") where T : class
        {
            int indexWidth = items.Count().ToString().Length;
            Console.WriteLine(
                $"{message}\n" +
                $"{new string(' ', indexWidth - 1)}0. Back"
                );
            while (true)
            {
                ShowList(items, selector);
                int choice = RequestInt();
                if (choice == 0) return null;
                if (choice > 0 && choice <= items.Count())
                    return items.ElementAt(choice - 1);
                Console.WriteLine("Invalid input! Try again.");
            }
        }
        private T? GetItemFromEnum<T>(IEnumerable<T>? items = null, string? message = "Chose and option:") where T : struct, Enum
        {
            var values = items ?? Enum.GetValues(typeof(T)).Cast<T>();
            int indexWidth = values.Count().ToString().Length;
            Console.WriteLine(
                $"{message}\n" +
                $"{new string(' ', indexWidth - 1)}0. Back"
                );
            while (true)
            {
                ShowList(values);
                int choice = RequestInt();
                if (choice == 0) return null;
                if (choice > 0 && choice <= values.Count())
                    return values.ElementAt(choice - 1);
                Console.WriteLine("Invalid input! Try again.");
            }
        }
        public void ShowMessage(string message)
        {
            Console.WriteLine(message);
            Console.ReadKey();
        }
        public void ShowError(string message, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ResetColor();
            ShowMessage("Press any key to continue...");
        }
        public void SelectionFlow<T>(
            string title,
            IEnumerable<T> items,
            Action<T> action,
            Func<T, string> nameSelector,
            Func<T, string>? statusSelector = null
            ) where T : class
        {
            UpdatePath(title);
            string itemName = typeof(T).Name.ToLower();
            while (true)
            {
                ShowScene();
                if (items == null || !items.Any())
                {
                    ShowMessage($"There are no {itemName}s in the list.");
                    break;
                }
                int maxNameLength = items.Max(i => nameSelector(i).Length) + 2;
                var selected = GetItemFromList(items, i =>
                {
                    string name = nameSelector(i).PadRight(maxNameLength);
                    string status = statusSelector != null ? $"\t{statusSelector(i)}" : "";
                    return name + status;
                });
                if (selected == null) break;
                action(selected);
            }
        }
        public bool RemoveEntity<T>(
            T entity,
            IList<T> collection,
            Func<T, string> nameSelector,
            Func<T, string> infoSelector
            ) where T : class//, IOccupiable
        {
            if (entity == null) return false;
            string typeName = entity.GetType().Name;
            if (!collection.Contains(entity))
            {
                ShowMessage($"There are no {nameSelector(entity)} in {typeName}s");
                return false;
            }
            if (entity is IOccupiable occupiableEntity)
            {
                if (occupiableEntity.IsBusy)
                {
                    ShowMessage($"Cannot remove a {typeName.ToLower()} which is currently in a lesson!");
                    return false;
                }
                Console.WriteLine($"Are you sure you want to delete:");
                Console.WriteLine($"{infoSelector(entity)}(y/n)?:");
            }
            if (Console.ReadLine()?.ToLower() == "y")
            {
                collection.Remove(entity);
                return true;
            }
            return false;
        }
    }
}
