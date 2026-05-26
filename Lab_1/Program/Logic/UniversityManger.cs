using Program.Models.Common;
using Program.Models.Entities;

namespace Program.Logic
{
    public class UniversityManger
    {
        public event EventHandler<bool>? ToggleBusyState;
        public event Action<Student>? OnStudentAdded;
        public List<Lesson> Lessons { get; } = new();
        public List<Teacher> Teachers { get; } = new();
        public List<Student> Students { get; } = new();
        public List<StudentsGroup> Groups { get; } = new();
        public List<Classroom> Classrooms { get; } = new();

        public UniversityManger()
        {

        }
        public void StartLesson(LessonContext context)
        {
            var result = ValidateLesson(context);

            if (!result.IsValid)
            {
                string allErrors = string.Join("\n", result.Errors);
                throw new InvalidOperationException($"Cannot start lesson:\n{allErrors}");
            }
            var handler = ActivityHandlerFactory.GetHandler(context.Activity!.Value);
            var lesson = new Lesson(context, handler);

            lesson.ActivityHandler.UpdateAdmissionStatus(lesson.Group, lesson.Subject);
            lesson.Start();

            Lessons.Add(lesson);
        }
        public void StopLesson(Lesson lesson)
        {
            lesson.Stop();
            Lessons.Remove(lesson);
        }
        public ValidationResult ValidateLesson(LessonContext context)
        {
            var result = new ValidationResult();

            if (!ValidateContext(context, result)) return result;
            ValidateParticipantAvailability(context, result);
            ValidateAcademicalCompatibility(context, result);
            ValidateComputersAmount(context, result);
            ValidatePhysicalResources(context, result);
            return result;
        }
        public bool ValidateContext(LessonContext context, ValidationResult result)
        {
            if (context.IsReady) return true;

            if (context.Room == null) result.Errors.Add("Classroom is not selected.");
            if (context.Group == null) result.Errors.Add("Group is not selected.");
            if (context.Teacher == null) result.Errors.Add("Teacher is not selected.");
            if (context.Subject == null) result.Errors.Add("Subject is not selected.");
            if (!context.Activity.HasValue) result.Errors.Add("Activity is not selected.");

            return false;
        }
        public void ValidateParticipantAvailability(LessonContext context, ValidationResult result)
        {
            foreach (var participant in context.GetParticipants())
            {
                if (participant.IsBusy)
                {
                    result.AddError($"{participant.GetName()} is busy.");
                    //return false;
                }
            }
            //return true;
        }
        public void ValidateAcademicalCompatibility(LessonContext context, ValidationResult result)
        {
            if (!context.Subject!.AllowedCourses.Contains(context.Group!.Course))
            {
                result.AddError($"{context.Subject} cannot be studied on {context.Group.Course} course.");
                //return false;
            }
            if (!context.Subject.AllowedActivities.Contains(context.Activity!.Value))
            {
                result.AddError($"{context.Subject} does not allow {context.Activity}.");
                //return false;
            }
            if (context.Group!.IsSubjectCompleted(context.Subject!))
            {
                result.AddError($"{context.Subject} were already learned by {context.Group.GetName()} group.");
            }
            //return true;
        }
        public void ValidatePhysicalResources(LessonContext context, ValidationResult result)
        {
            var (subject, teacher, room) = (context.Subject!, context.Teacher!, context.Room!);
            if (!teacher.Subjects.Contains(subject))
            {
                result.AddError($"{teacher.GetName()} cannot teach {subject}");
                //return false;
            }
            if (room.Type != subject.RequiredRoomType)
                result.AddError($"{context.Subject} cannot be studied in {room.Type}.");
            foreach (var requiredItem in subject.RequiredEquipment)
            {
                bool inRoom = room.Inventory.HasItem(requiredItem);
                bool withTeacher = teacher.Inventory.HasItem(requiredItem);

                if (!inRoom && !withTeacher)
                {
                    result.AddError($"Missing required equipment: {requiredItem}.");
                    //return false;
                }
            }
            //return true;
        }
        public void ValidateComputersAmount(LessonContext context, ValidationResult result)
        {
            int roomPCs = context.Room!.Inventory.GetItemCount(EquipmentType.PC) +
                context.Room.Inventory.GetItemCount(EquipmentType.Laptop);
            int needyStudents = context.Group!.Students
                .Where(s => !s.Inventory.HasItem(EquipmentType.Laptop))
                .Count();
            if (needyStudents > roomPCs)
            {
                result.AddError($"{needyStudents} students doesn't have a computer.");
                //return false;
            }
            //return true;
        }
        public void AddStudent(Student student)
        {
            Students.Add(student);
            OnStudentAdded?.Invoke(student);
        }
    }
}
