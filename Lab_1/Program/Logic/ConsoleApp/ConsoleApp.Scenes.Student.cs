using Program.Models.Entities;

namespace Program.Logic.ConsoleApp
{
    public partial class ConsoleApp
    {
        public void ShowStudentsList(List<Student> students)
        {
            SelectionFlow(
                "Students list",
                students,
                ShowStudentInfo,
                s => $"{s.FirstName} {s.LastName}",
                s => s.GetStatus()
                );
        }
        public void RemoveStudentFlow(List<Student> students)
        {
            SelectionFlow(
                "Students list",
                students,
                s => RemoveEntity(
                    s,
                    _manager.Students,
                    s => $"{s.FirstName} {s.LastName}",
                    s => s.ToString()
                    ),
                s => $"{s.FirstName} {s.LastName}",
                s => s.GetStatus()
                );
        }
        //public void CreateStudentFlow()
        //{
        //    UpdatePath("Creating student");

        //    Student newStudent = DataInitializer.CreateStudent();
        //    newStudent.OnDataChanged += () => ShowScene(newStudent.ToString());

        //    ShowScene(newStudent.ToString());

        //    newStudent.FirstName = RequestString(
        //        "Enter the first name", s => ValidateName(s),
        //        "Invalid format! Please use one capital and one or many lowerkey letters (e.g. Abcdefg)."
        //        );
        //    newStudent.LastName = RequestString(
        //        "Enter the last name", s => ValidateName(s),
        //        "Invalid Format! Please use one capital and one or many lowerkey letters (e.g. Abcdefg)."
        //        );
        //    var answer = RequestString(
        //        "Would you like to change the course? (y/n):",
        //        s => s.ToLower() == "y" || s.ToLower() == "n"
        //        );
        //    if (answer.ToLower() == "y")
        //    {
        //        newStudent.Course = RequestInt(
        //            "Enter the course (up to 4):",
        //            i => i > 0 && i <= 4
        //            );
        //    }
        //    ShowScene(newStudent.ToString());
        //    answer = RequestString(
        //        "Would you like to give him some stuff? (y/n):",
        //        s => s.ToLower() == "y" || s.ToLower() == "n"
        //        );
        //    if (answer.ToLower() == "y")
        //    {
        //        while (true)
        //        {
        //            if (!PromptAddItem(newStudent)) break;
        //        }
        //    }
        //    ShowScene(newStudent.ToString());

        //    newStudent.OnDataChanged -= () => ShowScene(newStudent.ToString());
        //    _manager.Students.Add(newStudent);
        //    Console.WriteLine("Students created successfully! Press any key...");
        //    Console.ReadKey();
        //}
        public void ShowStudentInfo(Student student)
        {
            UpdatePath("Student info");
            while (true)
            {
                string status = student.IsBusy ? "Busy" : "Available";
                string sceneContext =
                    "0. Back\n" +
                    "1. Add item\n" +
                    "2. Remove item\n" +
                    "3. Change group\n" +
                    "4. Change course\n" +
                    "5. Remove student\n";

                if (student.IsBusy) sceneContext += "6. Submit work\n";

                sceneContext +=
                    "=======Info:=======\n" +
                    student.ToString();

                ShowScene(sceneContext);
                int choice = RequestInt();
                switch (choice)
                {
                    case 0: return;
                    case 1: PromptAddItem(student); break;
                    case 2: PromptRemoveItem(student); break;
                    case 3: PromptChangeStudentGroup(student); break;
                    case 4: PromptChangeStudentCourse(student); break;
                    case 5:
                        if (RemoveEntity(
                            student,
                            _manager.Students,
                            s => $"{s.FirstName} {s.LastName}",
                            s => s.ToString())
                            ) return;
                        break;
                    case 6:
                        if (!student.IsBusy) break;
                        student.SubmitWork();
                        ShowMessage(student.Journal.GetFormattedRecords());
                        break;
                    default: break;
                }
            }
        }
        public void PromptChangeStudentCourse(Student student)
        {
            if (student.IsBusy)
            {
                ShowMessage("You can't change the group! A student is currently studying.");
                return;
            }
            if (student.Group != null)
            {
                ShowMessage("You can't change the course! A student is currently in group.");
                return;
            }
            var answer = RequestString(
                                $"Are you sure that you want to change the {student.FirstName} {student.LastName} course ({student.Course})? (y/n):",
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
                    student.Course = newCourse;
                    break;
                }
            }
        }
        public void PromptChangeStudentGroup(Student student)
        {
            var answer = RequestString(
                                $"Are you sure that you want to change the {student.FirstName} {student.LastName} group ({student.Group})? (y/n):",
                                s => s.ToLower() == "y" || s.ToLower() == "n"
                                );
            if (answer.ToLower() == "y")
            {
                if (student.IsBusy)
                {
                    ShowMessage("You can't change the group! A student is currently studying.");
                    return;
                }
                var availableGroups = _manager.Groups.Where(g => g != student.Group);
                var newGroup = GetItemFromList(availableGroups);
                if (newGroup == null) return;
                student.Group.RemoveStudent(student);
                newGroup.AddStudent(student);
                student.Group = newGroup;
                student.Course = newGroup.Course;
            }
        }
    }
}
