using Program.Models.Common;
using Program.Models.Entities;
using Program.Models.Subjects;

namespace Program.Logic
{
    public class DataInitializer
    {
        public static int _currentStudentID = 1;
        public static int _currentTeacherID = 1;
        public static int _currentRoomID = 1;

        public static string[] firstNames = { "Mykhailo", "Nazar", "Danylo", "Anna", "Anastasia", "Victoria", };
        public static string[] lastNames = { "Drannikov", "Skichko", "Davydenko", "Tokar", "Holz", "Tyshkevych" };

        public static List<string> SeedData(UniversityManger manager)
        {
            var errors = new List<string>();

            try
            {
                var teachers = GenerateTeachers(5);
                foreach (var teacher in teachers)
                {
                    manager.Teachers.Add(teacher);
                }

                var classrooms = GenerateClassrooms();
                foreach (var classroom in classrooms)
                {
                    manager.Classrooms.Add(classroom);
                }
            }
            catch (Exception ex)
            {
                errors.Add($"Infrastructure seeding error: {ex.Message}");
            }

            var groupsToCreate = new[]
            {
                ("AB-001", 19, 1),
                ("AB-010", 25, 2),
                ("AB-011", 40, 3),
                ("AB-100", 9, 1),
                ("AB-101", 20, 3),
                ("AB-110", 19, 1)
            };
            foreach (var (name, count, course) in groupsToCreate)
            {
                try
                {
                    var group = GenerateGroup(name, count, course);
                    manager.Groups.Add(group);
                    foreach (var student in group.Students)
                    {
                        manager.AddStudent(student);
                    }
                }
                catch (Exception ex)
                {
                    errors.Add(ex.Message);
                }
            }

            var targetGroup = manager.Groups.FirstOrDefault(g => g.Name == "AB-110");
            if (targetGroup != null)
            {
                for (int i = 0; i < 10 && i < targetGroup.Students.Count; i++)
                    targetGroup.Students[i].Inventory.RemoveItem(EquipmentType.Laptop);
            }
            return errors;
        }

        public static Student CreateStudent(string? firstName = null, string? lastName = null, int? course = null)
        {
            return new Student(_currentStudentID++, firstName, lastName, course);
        }
        public static Teacher CreateTeacher(string? firstName = null, string? lastName = null, List<Subject>? subjects = null)
        {
            return new Teacher(_currentTeacherID++, firstName, lastName, subjects);
        }
        public static Classroom CreateClassroom(RoomType? type = null)
        {
            return new Classroom(_currentRoomID++, type);
        }
        public static StudentsGroup CreateGroup(string? name = null, int? course = null)
        {
            return new StudentsGroup(name, course);
        }
        public static StudentsGroup GenerateGroup(string? name = null, int? numberOfStudents = StudentsGroup.MinStudents, int? course = null)
        {
            StudentsGroup group = CreateGroup(name, course);

            ArgumentNullException.ThrowIfNull(numberOfStudents);

            foreach (var student in GenerateStudents(numberOfStudents.Value, course ?? 1))
            {
                student.Inventory.AddItem(EquipmentType.Laptop);
                student.Group = group;
                group.AddStudent(student);
            }

            return group;
        }
        public static List<Student> GenerateStudents(int count, int course)
        {
            var students = new List<Student>();

            for (int i = 0; i < count; i++)
            {
                var fullName = GenerateName();
                string firstName = fullName[0];
                string lastName = fullName[1];
                if (lastName == lastNames[0])
                    for (int j = 3; j < firstNames.Length; j++)
                        if (firstName == firstNames.ElementAt(j)) lastName = "Drannikova";

                Student student = CreateStudent(firstName, lastName, course);

                students.Add(student);
            }

            return students;
        }
        public static List<Teacher> GenerateTeachers(int count)
        {
            var teachers = new List<Teacher>();

            var availableSubjects = SubjectCatalog.AllSubjectNames;

            for (int i = 0; i < count; i++)
            {
                var fullName = GenerateName();
                string firstName = fullName[0];
                string lastName = fullName[1];
                if (lastName == lastNames[0])
                    for (int j = 3; j < firstNames.Length; j++)
                        if (firstName == firstNames.ElementAt(j)) lastName = "Drannikova";

                var teacherSubjects = new List<Subject>();

                Subject subject = SubjectCatalog.Get(availableSubjects[i % availableSubjects.Count]);

                teacherSubjects.Add(subject);

                Teacher teacher = CreateTeacher(firstName, lastName, teacherSubjects);
                teacher.Inventory.AddItem(EquipmentType.Laptop, 2);
                teacher.Inventory.AddItem(EquipmentType.AudioSystem);

                teachers.Add(teacher);
            }

            return teachers;
        }
        public static List<Classroom> GenerateClassrooms()
        {
            var classrooms = new List<Classroom>();

            var roomTypes = (RoomType[]) Enum.GetValues(typeof(RoomType));

            Classroom classroom = CreateClassroom(RoomType.LectureHall);
            classrooms.Add(classroom);

            classroom = CreateClassroom(RoomType.ComputerClass);
            classrooms.Add(classroom);

            classroom = CreateClassroom(RoomType.ComputerClass);
            for (int i = 0; i < 20; i++)
                classroom.Inventory.AddItem(EquipmentType.PC);
            classrooms.Add(classroom);

            classroom = CreateClassroom(RoomType.ComputerClass);
            for (int i = 0; i < 10; i++)
                classroom.Inventory.AddItem(EquipmentType.PC);
            classrooms.Add(classroom);

            return classrooms;
        }
        public static string[] GenerateName()
        {
            string[] result = new string[2];
            int fIdx = new Random().Next(firstNames.Length);
            int lIdx = new Random().Next(lastNames.Length);
            string fName = firstNames[fIdx];
            string lName = lastNames[lIdx];
            if (lIdx == 0 && fIdx >= 3)
                lName += "a";
            result[0] = fName;
            result[1] = lName;
            return result;
        }
    }
}
