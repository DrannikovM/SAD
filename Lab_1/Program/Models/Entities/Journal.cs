using Program.Models.Common;
using Program.Models.Subjects;
using System.Text;

namespace Program.Models.Entities
{
    public class Journal
    {
        private readonly Student _owner;
        private readonly Dictionary<Subject, Dictionary<ActivityType, List<int>>> _records = new();
        public Dictionary<Subject, Dictionary<ActivityType, List<int>>> Records { get => _records; }
        public event EventHandler<GradeChangedEventArgs>? OnGradeAdded;
        public Journal(Student owner)
        {
            _owner = owner;
        }
        public void AddGrade(Subject subject, ActivityType activity, int grade)
        {
            if (!_records.ContainsKey(subject))
            {
                _records[subject] = new Dictionary<ActivityType, List<int>>();
            }
            if (!_records[subject].ContainsKey(activity))
            {
                _records[subject][activity] = new List<int>();
            }
            _records[subject][activity].Add(grade);

            OnGradeAdded?.Invoke(this, new GradeChangedEventArgs(_owner, subject, activity, grade));
        }
        public string GetFormattedRecords()
        {
            var sb = new StringBuilder();
            foreach (var subject in _records)
            {
                sb.AppendLine($"{subject.Key.Name}:");
                foreach (var activity in subject.Value)
                {
                    string grades = string.Join(", ", activity.Value);
                    sb.AppendLine($"  {activity.Key}: {grades}");
                }
            }
            return sb.ToString();
        }
        public bool IsSubjectCompleted(Subject subject)
        {
            if (!_records.TryGetValue(subject, out var activities))
                return false;
            bool hasExam = activities.TryGetValue(ActivityType.Exam, out var examGrades) && examGrades.Any();
            bool hasCredit = activities.TryGetValue(ActivityType.Credit, out var creditGrades) && creditGrades.Any();

            return hasExam || hasCredit;
        }
    }
}
