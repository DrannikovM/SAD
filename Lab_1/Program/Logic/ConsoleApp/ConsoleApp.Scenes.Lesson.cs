using Program.Models.Common;
using Program.Models.Entities;
using Program.Models.Subjects;

namespace Program.Logic.ConsoleApp
{
    public partial class ConsoleApp
    {
        public Scene ShowLessonMenu()
        {
            UpdatePath("Lessons");
            string sceneContext =
                "0. Back\n" +
                "1. Start lesson\n" +
                "2. View active lessons";

            ShowScene(sceneContext);
            int choice = RequestInt();
            switch (choice)
            {
                case 0: return Scene.Main;
                case 1: CreateLessonFlow(); return Scene.Lesson;
                case 2: ShowLessonList(); return Scene.Lesson;
                default: return Scene.Lesson;
            }
        }
        public void ShowLessonList()
        {
            SelectionFlow(
                "Lessons list",
                _manager.Lessons,
                ShowLessonInfo,
                l => $"\t{l.Subject} {l.Activity}\n\t{l.Teacher.GetName()}\n\t{l.Group.Name}" // fix output
                //l => "Running"
                );
        }
        public void ShowLessonInfo(Lesson lesson)
        {
            UpdatePath("Lesson info");
            string sceneContext =
                lesson.ToString() + "\n" +
                "0.\tBack\n" +
                "1.\tManage group\n" +
                "2.\tManage teacher\n" +
                "3.\tStop lesson\n";
            if (lesson.Activity == ActivityType.Credit)
                sceneContext += "4.\tGrade students\n";
            sceneContext += "\n!!!DEBUG!!!\n\n9.\tAuto submission of required works for all group.\n";
            ShowScene(sceneContext);
            int choice = RequestInt();
            switch (choice)
            {
                case 0: return;
                case 1: ShowGroupInfo(lesson.Group); break;
                case 2: ShowTeacherInfo(lesson.Teacher); break;
                case 3: _manager.StopLesson(lesson); return;
                case 4:
                    if (lesson.Activity != ActivityType.Credit) break;
                    lesson.GradeAllStudents();
                    break;
                case 9:
                    var report = lesson.AutoSubmitRequiredWorks();
                    string submissionResult = $"Successfully submitted works for {lesson.Group.Students.Count() - report.Count()} students.";
                    if (report.Any()) submissionResult +=
                            "\n\t" +
                            string.Join("\n\t", report);
                    ShowMessage(submissionResult);
                    break;
                default: break;
            }
        }
        public void CreateLessonFlow()
        {
            UpdatePath("Creating lesson");

            var lessonContext = new LessonContext();
            lessonContext.OnDataChanged += () => ShowScene(lessonContext.ToString());

            int maxNameLength;

            ShowScene(lessonContext.ToString());

            if (!SubjectCatalog.AllSubjects.Any())
            {
                ShowMessage("There are no subjects to select.");
                return;
            }
            lessonContext.Subject = GetItemFromList(SubjectCatalog.AllSubjects, null, "Select the subject:");
            if (lessonContext.Subject == null) return;

            var allActivities = Enum.GetValues<ActivityType>();
            //var allowedActivities = allActivities.Where(a => lessonContext.Subject.AllowedActivities.Contains(a));
            lessonContext.Activity = GetItemFromEnum(allActivities, "Select the activity:");
            if (!lessonContext.Activity.HasValue) return;
            //var eligibleTeacher = _manager.Teachers.Where(t => t.Subjects.Contains(subject) && !t.IsBusy).ToList();
            if (!_manager.Teachers.Any())
            {
                ShowMessage("There are no teachers to select.");
                return;
            }
            maxNameLength = _manager.Teachers.Max(t => t.GetName().Length + 2); 
            lessonContext.Teacher = GetItemFromList(
                _manager.Teachers,
                t => $"{t.GetName().PadRight(maxNameLength)}{t.GetStatus()}\n    {String.Join(", ", t.Subjects)}",
                "Select the teacher:"
                );

            if (lessonContext.Teacher == null) return;

            if (!_manager.Groups.Any())
            {
                ShowMessage("There are no groups to select.");
                return;
            }
            var activityHandler = ActivityHandlerFactory.GetHandler(lessonContext.Activity.Value);
            var eligibleGroups = activityHandler.GetEligibleGroups(_manager.Groups);
            lessonContext.Group = GetItemFromList(
                eligibleGroups,
                g => $"{g.Name} Course: {g.Course}\t{g.GetStatus()}",
                "Select the group:"
                );
            if (lessonContext.Group == null) return;
            //activityHandler.UpdateAdmissionStatus(lessonContext.Group, lessonContext.Subject);

            //var eligibleRooms = _manager.Classrooms.Where(r => r.Type == subject.RequiredRoomType);
            if (!_manager.Classrooms.Any())
            {
                ShowMessage("There are no classrooms to select.");
                return;
            }
            lessonContext.Room = GetItemFromList(
                _manager.Classrooms,
                r => r.Type == RoomType.ComputerClass ? $"{r.GetName()} (pc's: {r.Inventory.GetItemCount(EquipmentType.PC)})" : $"{r.GetName()} {r.GetStatus()}",
                "Select the classroom:"
                );
            if (lessonContext.Room == null) return;

            try
            {
                _manager.StartLesson(lessonContext);
                ShowMessage("Lesson started successfully!");
            }
            catch (InvalidOperationException ex)
            {
                var errors = ex.Message.Replace("Cannot start lesson:\n", "").Split("\n");
                var report = string.Join("\n[!] ", errors);
                ShowError(report, ConsoleColor.Red);
            }
        }
        public void StopLessonFlow()
        {
            SelectionFlow(
                "Canceling lesson",
                _manager.Lessons,
                l => RemoveEntity(
                    l,
                    _manager.Lessons,
                    l => $"\t{l.Subject} {l.Activity}\n\t{l.Teacher.GetName()}\n\t{l.Group.Name}",
                    l => ""
                    ),
                l => $"\t{l.Subject} {l.Activity}\n\t{l.Teacher.GetName()}\n\t{l.Group.Name}",
                l => ""
                );
        }
    }
}
