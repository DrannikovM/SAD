using Program.Models.Common;
using Program.Models.Subjects;

namespace Program.Models.Entities
{
    public class Teacher : Person, IOccupiable
    {
        private event Action? OnSubjectsChanged;
        public bool IsBusy { get; private set; }
        private List<Subject> _subjects = new();
        public IReadOnlyList<Subject> Subjects => _subjects.AsReadOnly();

        public Teacher(int id, string? firstName = null, string? lastName = null, List<Subject>? subjects = null) :
            base(id, firstName, lastName)
        {
            IsBusy = false;
            _subjects = subjects ?? new List<Subject>();
            OnSubjectsChanged += () => NotifyDataChanged();
        }
        public void AddSubject(Subject subject)
        {
            if (Subjects.Contains(subject))
                throw new InvalidOperationException("Teacher is already qualified to teach this subject.");
            _subjects.Add(subject);
            OnSubjectsChanged?.Invoke();
        }
        public void RemoveSubject(Subject subject)
        {
            if (!Subjects.Contains(subject))
                throw new InvalidOperationException("Teacher is not assigned to teach this subject.");
            _subjects.Remove(subject);
            OnSubjectsChanged?.Invoke();
        }
        public void GradeStudent(Student student, Subject subject, ActivityType activity, int grade)
        {
            var journal = student.Journal;
            journal.AddGrade(subject, activity, grade);
        }
        public string GetStatus()
        {
            return IsBusy ? "Busy" : "Available";
        }
        public string GetName()
        {
            return $"{FirstName} {LastName}";
        }
        public string SubjectsToString()
        {
            if (Subjects == null || !Subjects.Any()) return "\tEmpty\n";
            var lines = Subjects.Select(s => $"\t{s.Name}");
            return string.Join("\n", lines) + "\n";
        }
        public void HandleStateChange(object? sender, bool state)
        {
            if (IsBusy != state) IsBusy = state;
        }
        public void HandleSubmission(object? sender, SubmissionEventArgs args, int? grade)
        {
            GradeStudent(args.Student, args.Subject, args.Activity, grade ?? new Random().Next(3, 6));
        }
        public override string ToString()
        {
            return 
                $"Name: {GetName()}\n" +
                $"ID: {Id}\n" +
                $"Status:\t{GetStatus()}\n" +
                $"Subjects:\n{SubjectsToString()}" +
                $"Inventory:\n\t{Inventory.ToString()}\n";
        }
    }
}
