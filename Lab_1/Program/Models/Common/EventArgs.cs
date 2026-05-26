using Program.Models.Entities;
using Program.Models.Subjects;

namespace Program.Models.Common
{
    public class GradeChangedEventArgs : EventArgs
    {
        public Student Student { get; }
        public Subject Subject { get; }
        public ActivityType Activity { get; }
        public int Grade { get; }

        public GradeChangedEventArgs(Student student, Subject subject, ActivityType activity, int grade)
        {
            Student = student;
            Subject = subject;
            Activity = activity;
            Grade = grade;
        }
    }
    public class SubmissionEventArgs : EventArgs
    {
        public Student Student { get; }
        public Subject Subject { get; }
        public ActivityType Activity { get; }

        public SubmissionEventArgs(Student student, Subject subject, ActivityType activity)
        {
            Student = student;
            Subject = subject;
            Activity = activity;
        }
    }
}
