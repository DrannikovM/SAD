using Program.Models.Common;
using Program.Models.Entities;
using Program.Models.Subjects;

namespace Program.Logic.ConsoleApp
{
    public partial class ConsoleApp
    {
        public Scene ShowTeacherMenu()
        {
            UpdatePath("Teacher menu");
            string context =
                "Chose an option:\n" +
                "0. Back\n" +
                "1. View all teachers\n" +
                "2. Create a teacher (manual)\n" +
                "3. Generate random teachers\n" +
                "4. Remove a teacher";

            ShowScene(context);
            int choice = RequestInt();
            switch (choice)
            {
                case 0: return Scene.Main;
                case 1: ShowTeacherList(); return Scene.Teacher;
                case 2: CreateTeacherFlow(); return Scene.Teacher;
                case 3: TeacherGeneratorFlow(); return Scene.Teacher;
                case 4: RemoveTeacherFlow(); return Scene.Teacher;
                default: return Scene.Teacher;
            }
        }
        public List<Subject> GetSubjects(SelectionFilter filter, Teacher? teacher = null)
        {
            var teacherSubjects = teacher?.Subjects ?? Enumerable.Empty<Subject>();
            return filter switch
            {
                SelectionFilter.All => _allSubjects,
                SelectionFilter.Owned => teacherSubjects.ToList(),
                SelectionFilter.Missing => _allSubjects.Except(teacherSubjects).ToList(),
                _ => new List<Subject>()
            };
        }
        public void ShowTeacherList()
        {
            SelectionFlow(
                "Teachers list",
                _manager.Teachers,
                ShowTeacherInfo,
                t => $"{t.FirstName} {t.LastName}",
                t => t.GetStatus()
                );
        }
        public void RemoveTeacherFlow()
        {
            SelectionFlow(
                "Removing teacher",
                _manager.Teachers,
                t => RemoveEntity(
                    t,
                    _manager.Teachers,
                    t => $"{t.FirstName} {t.LastName}",
                    t => t.ToString()
                    ),
                t => $"{t.FirstName} {t.LastName}",
                t => t.GetStatus()
                );
        }
        public void CreateTeacherFlow()
        {
            UpdatePath("Creating teacher");

            var allSubjects = SubjectCatalog.AllSubjectNames;

            Teacher newTeacher = DataInitializer.CreateTeacher();
            newTeacher.OnDataChanged += () => ShowScene(newTeacher.ToString());

            ShowScene(newTeacher.ToString());

            newTeacher.FirstName = RequestString(
                "Enter the first name", s => ValidateName(s),
                "Invalid format! Please use one capital and one or many lowerkey letters (e.g. Abcdefg)."
                );
            newTeacher.LastName = RequestString(
                "Enter the last name", s => ValidateName(s),
                "Invalid Format! Please use one capital and one or many lowerkey letters (e.g. Abcdefg)."
                );

            var answer = RequestString(
                "Add subjects? (y/n):",
                s => s.ToLower() == "y" || s.ToLower() == "n"
                );
            if (answer.ToLower() == "y")
            {
                while (true)
                {
                    if (!GetSubjects(SelectionFilter.Missing, newTeacher).Any())
                    {
                        ShowMessage("There are not any subjects to claim.");
                        break;
                    }
                    if (!PromptAddSubject(newTeacher)) break;
                }
            }
            ShowScene(newTeacher.ToString());
            answer = RequestString(
                "Would you like to give him some stuff? (y/n):",
                s => s.ToLower() == "y" || s.ToLower() == "n"
                );
            if (answer.ToLower() == "y")
            {
                while (true)
                {
                    if (!PromptAddItem(newTeacher)) break;
                }
            }
            ShowScene(newTeacher.ToString());

            newTeacher.OnDataChanged -= () => ShowScene(newTeacher.ToString());
            _manager.Teachers.Add(newTeacher);
            ShowMessage("Teacher created successfully! Press any key...");
        }
        public void TeacherGeneratorFlow()
        {
            UpdatePath("Generating teacher");
            ShowScene();

            int numberOfTeachers = RequestInt("Enter the amount of the teachers you need (up to 10):", c => c > 0 && c <= 10);

            _manager.Teachers.AddRange(DataInitializer.GenerateTeachers(numberOfTeachers));
        }
        public void ShowTeacherInfo(Teacher teacher)
        {
            UpdatePath("Teacher details");
            while (true)
            {
                string sceneContext =
                    "0. Back\n" +
                    "1. Add subject\n" +
                    "2. Remove subject\n" +
                    "3. Add item\n" +
                    "4. Remove item\n" +
                    "5. Remove teacher\n" +
                    "=======Info:=======\n" +
                    teacher.ToString();

                ShowScene(sceneContext);
                int choice = RequestInt();
                switch (choice)
                {
                    case 0: return;
                    case 1: PromptAddSubject(teacher); break;
                    case 2: PromptRemoveSubject(teacher); break;
                    case 3: PromptAddItem(teacher); break;
                    case 4: PromptRemoveItem(teacher); break;
                    case 5: 
                        if (RemoveEntity(
                            teacher,
                            _manager.Teachers,
                            t => $"{t.FirstName} {t.LastName}",
                            t => t.ToString())
                            ) return;
                        break;
                    default: break;
                }
            }
        }
    }
}
