using Program.Models.Common;

namespace Program.Models.Subjects
{
    public static class SubjectCatalog
    {
        private static readonly Dictionary<string, Subject> _subjects = new();
        //make list of subjects instead of their names
        public static List<string> AllSubjectNames => _subjects.Keys.ToList();
        public static List<Subject> AllSubjects => _subjects.Values.ToList();
        static SubjectCatalog()
        {
            var oop = new Subject("OOP")
            {
                AllowedCourses = { 1 },
                AllowedActivities =
                {
                    ActivityType.Lecture,
                    ActivityType.LabWork,
                    ActivityType.CourseWork,
                    ActivityType.MTW,
                    ActivityType.Exam,
                    ActivityType.Credit
                },
                RequiredRoomType = RoomType.ComputerClass,
                RequiredActivities =
                {
                    {ActivityType.LabWork, 1},
                    {ActivityType.CourseWork, 1},
                    {ActivityType.MTW, 1},
                    {ActivityType.Exam, 1}
                }
            };
            var english = new Subject("English")
            {
                AllowedCourses = { 1, 2 },
                AllowedActivities =
                {
                    ActivityType.PracticalWork,
                    ActivityType.Reading,
                    ActivityType.WritingTests,
                    ActivityType.Speaking,
                    ActivityType.MTW,
                    ActivityType.Exam,
                    ActivityType.Credit
                },
                RequiredRoomType = RoomType.LectureHall,
                RequiredEquipment =
                {
                    EquipmentType.AudioSystem
                },
                RequiredActivities =
                {
                    {ActivityType.PracticalWork, 1},
                    {ActivityType.Reading, 1},
                    {ActivityType.WritingTests, 1},
                    {ActivityType.Speaking, 1},
                    {ActivityType.MTW, 1},
                    {ActivityType.Exam, 1}
                }
            };
            var architecture = new Subject("PC Architecture")
            {
                AllowedCourses = { 2 },
                AllowedActivities =
                {
                    ActivityType.Lecture,
                    ActivityType.LabWork,
                    ActivityType.CourseWork,
                    ActivityType.MTW,
                    ActivityType.Exam
                },
                RequiredRoomType = RoomType.ComputerClass,
                RequiredActivities =
                {
                    {ActivityType.Lecture, 1},
                    {ActivityType.LabWork, 1},
                    {ActivityType.CourseWork, 1},
                    {ActivityType.MTW, 1},
                    {ActivityType.Exam, 1}
                }
            };
            _subjects.Add(oop.Name, oop);
            _subjects.Add(english.Name, english);
            _subjects.Add(architecture.Name, architecture);
        }
        public static Subject Get(string name)
        {
            if (_subjects.TryGetValue(name, out var existingSubject))
            {
                return existingSubject;
            }

            throw new KeyNotFoundException($"Subject '{name}' is not registered in the SubjectCatalog.");
        }
    }
}
