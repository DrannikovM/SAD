using Program.Models.Common;
using Program.Models.Subjects;

namespace Program.Models.Entities
{
    public class Lesson
    {
        public Classroom Room { get; }
        public StudentsGroup Group { get; }
        public Teacher Teacher { get; }
        public Subject Subject { get; }
        public ActivityType Activity { get; }
        public LessonContext Context { get; }
        public ILessonActivityHandler ActivityHandler { get; }
        //public bool IsActive { get; private set; }
        public event Action<object, bool>? StateChanged;
        public event EventHandler<SubmissionEventArgs>? OnSubmissionReceived;
        public Lesson(LessonContext context, ILessonActivityHandler activityHandler)
        {
            Context = context;
            ActivityHandler = activityHandler;
            Room = context.Room!;
            Group = context.Group!;
            Teacher = context.Teacher!;
            Subject = context.Subject!;
            Activity = context.Activity!.Value;

            foreach (var participant in Context.GetParticipants())
                StateChanged += participant.HandleStateChange;

            foreach (var student in Context.Group!.Students)
            {
                if (student.IsAdmitted)
                    student.OnWorkSubmitted += HandleStudentSubmission;
            }

            OnSubmissionReceived += (sender, args) => Context.Teacher!.HandleSubmission(sender, args, null);
        }
        private void HandleStudentSubmission(Student student)
        {
            if (!student.IsAdmitted)
                throw new WorkSubmissionException($"Student {student.GetName()} does not allowed to submission.");
            if (Activity == ActivityType.Credit)
                throw new WorkSubmissionException("Credit testing completes automatically. Students does not allowed to submission.");
            if (Activity == ActivityType.Exam)
            {
                if (student.Journal.Records.TryGetValue(Subject, out var activities))
                {
                    if (activities.TryGetValue(Activity, out var grades))
                    {
                        throw new InvalidOperationException($"Student {student.GetName()} already passed {Subject.Name} exam!");
                    }
                }
            }
            var args = new SubmissionEventArgs(student, Subject, Activity);
            OnSubmissionReceived?.Invoke(this, args);
        }
        public void GradeAllStudents()
        {
            foreach (var student in Group.Students)
            {
                if (!student.IsAdmitted) continue;
                var records = student.Journal.Records;
                if (!records.TryGetValue(Subject, out var activities)) continue;
                double sumOfGrades = 0;
                double amountOfGrades = 0;
                foreach (var activity in activities)
                {
                    foreach (var grade in activity.Value)
                    {
                        sumOfGrades += grade;
                        amountOfGrades++;
                    }
                }
                if (amountOfGrades > 0)
                {
                    int creditGrade = (int) Math.Round(sumOfGrades / amountOfGrades);
                    var args = new SubmissionEventArgs(student, Subject, Activity);
                    Context.Teacher!.HandleSubmission(this, args, creditGrade);
                }
            }
        }
        public List<string> AutoSubmitRequiredWorks()
        {
            int successCount = 0;
            var report = new List<string>();
            var activitiesToSubmit = Subject.RequiredActivities
                    .Where(ra => ra.Key != ActivityType.Exam && ra.Key != ActivityType.Credit);
            foreach (var activityReq in activitiesToSubmit)
            {
                var currentType = activityReq.Key;
                int countNeeded = activityReq.Value;

                foreach (var student in Group.Students)
                {
                    student.HandleAdmissionChange(this, true);

                    for (int i = 0; i < countNeeded; i++)
                    {
                        try
                        {
                            var args = new SubmissionEventArgs(student, Subject, currentType);
                            Context.Teacher!.HandleSubmission(this, args, null);
                            successCount++;
                        }
                        catch (WorkSubmissionException e)
                        {
                            report.Add(student.GetName());
                            break;
                        }
                    }
                }
            }
            return report;
        }
        public void Start()
        {
            StateChanged?.Invoke(this, true);
        }
        public void Stop()
        {
            StateChanged?.Invoke(this, false);

            StateChanged = null;
            OnSubmissionReceived = null;
        }
        public override string ToString()
        {
            return
                $"Subject:\t{Context.Subject!.Name}\n" +
                $"Activity:\t{Context.Activity}\n" +
                $"Teacher:\t{Context.Teacher!.GetName()}\n" +
                $"Group:\t\t{Context.Group!.Name}\n" +
                $"Classroom:\t{Context.Room!.GetName()}";
        }
    }
}
