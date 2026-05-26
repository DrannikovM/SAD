using Program.Models.Common;

namespace Program.Models.Entities
{
    public class Student : Person, IOccupiable
    {
        private event Action? OnCourseChanged;
        public event Action<Student>? OnWorkSubmitted;
        public bool IsBusy { get; private set; }
        public bool IsAdmitted { get; private set; }
        private int _course;
        public int Course { get => _course; set { _course = value; OnCourseChanged?.Invoke(); } }
        private StudentsGroup _group;
        public StudentsGroup Group { get => _group; set { _group = value; NotifyDataChanged(); } }
        public Journal Journal { get; } = new Journal();

        public Student(int id, string? firstName = null, string? lastName = null, int? course = null, StudentsGroup? group = null) :
            base(id, firstName, lastName)
        {
            IsBusy = false;
            IsAdmitted = true;
            Course = course ?? 1;
            Group = group;
            OnCourseChanged += () => NotifyDataChanged();
        }
        public string GetStatus()
        {
            return IsBusy ? "Busy" : "Available";
        }
        public string GetName()
        {
            return $"{FirstName} {LastName}";
        }
        public void ChangeCourse(int course)
        {
            if (course < 1 || course >= 4)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(course),
                    course,
                    "Course cannot be negative"
                    );
            }
            Course = course;
            OnCourseChanged?.Invoke();
        }
        public void SubmitWork()
        {
            OnWorkSubmitted?.Invoke(this);
        }
        public void HandleStateChange(object? sender, bool state)
        {
            if (IsBusy != state) IsBusy = state;
        }
        public void HandleAdmissionChange(object? sender, bool admission)
        {
            if (IsAdmitted != admission) IsAdmitted = admission;
        }
        public override string ToString()
        {
            return
                $"Name: {GetName()}\n" +
                $"ID: {Id}\n" +
                $"Course:\t{Course}\n" +
                $"Status:\t{GetStatus()}\n" +
                $"Group:\t" +
                $"Inventory:\n\t{Inventory.ToString()}\n";
        }
    }
}
