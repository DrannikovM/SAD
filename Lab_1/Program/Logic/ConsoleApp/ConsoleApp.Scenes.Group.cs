using Program.Models.Common;
using Program.Models.Entities;
using Program.Models.Subjects;

namespace Program.Logic.ConsoleApp
{
    public partial class ConsoleApp
    {
        public Scene ShowGroupMenu()
        {
            UpdatePath("Group menu");
            string context =
                "Choose an option:\n" +
                "0. Back\n" +
                "1. View all groups\n" +
                "2. Generate a group\n" +
                "3. Remove a group";

            ShowScene(context);
            int choice = RequestInt();
            switch (choice)
            {
                case 0: return Scene.Main;
                case 1: ShowGroupList(); return Scene.Group;
                case 2: GroupGeneratorFlow(); return Scene.Group;
                case 3: RemoveGroupFlow(); return Scene.Group;
                default: return Scene.Group;
            }
        }
        public void ShowGroupList()
        {
            SelectionFlow(
                "Groups list",
                _manager.Groups,
                ShowGroupInfo,
                g => g.Name,
                g => g.GetStatus()
                );
        }
        public void RemoveGroupFlow()
        {
            SelectionFlow(
                "Removeing group",
                _manager.Groups,
                g =>
                {
                    if (!g.CanBeRemoved(out string error))
                    {
                        Log(error, ConsoleColor.Red);
                        return;
                    }
                    RemoveEntity(
                        g,
                        _manager.Groups,
                        g => g.Name,
                        g => g.ToString()
                        );
                },
                g => g.Name,
                g => g.GetStatus()
                );
        }
        public void ShowGroupInfo(StudentsGroup group)
        {
            UpdatePath("Group details");
            while (true)
            {
                // changed AllStudents to Students
                string status = group.IsBusy ? "Busy" : "Available";
                var students = string.Empty;
                if (!group.Students.Any()) students = "\tEmpty\n";
                else
                {
                    int i = 1;
                    foreach (var student in group.Students)
                    {
                        students += $"  {i++}. {student.ToString()}\n";
                    }
                }

                string sceneContext =
                    "0. Back\n" +
                    "1. Manage students\n" +
                    "2. Change group name\n" +
                    "3. Change group course\n" +
                    "4. Remove group\n";
                    
                if (group.IsBusy)
                    sceneContext += "5. Submit work for every student\n";

                sceneContext +=
                    "=======Info:=======\n" +
                    group.ToString() +
                    $"Students ({group.Students.Count()}):";

                ShowScene(sceneContext);
                
                int choice = RequestInt();
                switch (choice)
                {
                    case 0: return;
                    case 1: ShowStudentsList(group.Students.ToList()); break;
                    case 2: PromptChangeGroupName(group); break;
                    case 3: PromptChangeGroupCourse(group); break;
                    case 4:
                        if (!group.CanBeRemoved(out string error))
                        {
                            Log(error, ConsoleColor.Red);
                            break;
                        }
                        if (RemoveEntity(
                            group,
                            _manager.Groups,
                            g => group.Name,
                            g => g.ToString()
                            )) return;
                        break;
                    case 5:
                            if (!group.IsBusy) break;
                            SubmitFullGroup(group);
                            break;
                    default: break;
                }
            }
        }
        private void SubmitFullGroup(StudentsGroup group)
        {
            var admissionErrors = new List<string>();
            foreach (var student in group.Students)
            {
                try
                {
                    student.SubmitWork();
                }
                catch (WorkSubmissionException e)
                {
                    admissionErrors.Add(student.GetName());
                }
            }
            if (admissionErrors.Any())
            {
                Log($"Followed students are not admitted to submission:\n\t{string.Join("\n\t", admissionErrors)}", ConsoleColor.Yellow);
            }
        }
        public void GroupGeneratorFlow()
        {
            UpdatePath("Generating group");

            var newGroup = DataInitializer.CreateGroup();
            newGroup.OnDataChanged += () => ShowScene(newGroup.ToString());

            PromptChangeGroupName(newGroup);

            var numberOfStudents = RequestInt(
                $"Enter the amount of students in group (from {StudentsGroup.MinStudents} to {StudentsGroup.MaxStudents}):",
                i => i > StudentsGroup.MinStudents && i <= StudentsGroup.MaxStudents
                );
            var course = RequestInt(
                "Enter the course of the group (1-4):",
                i => i > 0 && i <= 4
            );

            var students = DataInitializer.GenerateStudents(numberOfStudents, course);
            foreach (var student in students)
            {
                student.Inventory.AddItem(Models.Common.EquipmentType.Laptop);
                student.Group = newGroup;
                newGroup.AddStudent(student);
            }
            newGroup.OnDataChanged -= () => ShowScene(newGroup.ToString());
            _manager.Groups.Add(newGroup);
            ShowMessage($"Group of {numberOfStudents} students on {course} course created successfully!. Press any key...");
        }
        public void PromptChangeGroupName(StudentsGroup group)
        {
            if (group.IsBusy)
            {
                ShowMessage("You can't change the name! The group is currently studying.");
                return;
            }
            bool haveName = group.GetName() == "*GroupName*" ? false : true;
            string message = haveName
                ? $"Are you sure that you want to change the {group.Name} name? (y/n):"
                : "Enter the group name (e.g. AB-123):";
            if (haveName)
            {
                var answer = RequestString(
                $"Are you sure that you want to change the {group.Name} name? (y/n):",
                s => s.ToLower() == "y" || s.ToLower() == "n"
                );
                if (answer.ToLower() == "y")
                {
                    PromptGroupName(group, message);
                }
                return;
            }
            PromptGroupName(group, message);
        }
        public string RequestGroupName(StudentsGroup group, string message)
        {
            return RequestString(
            //"Enter new group name (e.g. AB-123):",
            message,
            ValidateGroupName,
            "Invalid format! Group name must contain two capital letters, a hyphen, and three digits (e.g. AB-123)."
            );
        }
        public void PromptGroupName(StudentsGroup group, string message)
        {
            while (true)
            {
                var newName = RequestGroupName(group, message);
                var groupNames = _manager.Groups.Select(g => g.Name).ToList();
                if (group.Name == newName) break;
                if (groupNames.Contains(newName))
                {
                    Console.WriteLine("Name is occupied! Try another name.");
                    continue;
                }
                group.Name = newName;
                break;
            }
        }
        public void PromptChangeGroupCourse(StudentsGroup group)
        {
            if (group.IsBusy)
            {
                ShowMessage("You can't change the course! The group is currently studying.");
                return;
            }
            var answer = RequestString(
                                $"Are you sure that you want to change the {group.Name} course ({group.Course})? (y/n):",
                                s => s.ToLower() == "y" || s.ToLower() == "n"
                                );
            if (answer.ToLower() == "y")
            {
                while (true)
                {

                    var newCourse = RequestInt(
                    "Enter new course (1-4):",
                    c => c > 0 && c <= 4
                    );
                    group.Course = newCourse;
                    foreach (var student in group.Students) // changed AllStudents to Students
                        student.Course = newCourse;
                    break;
                }
            }
        }
    }
}
