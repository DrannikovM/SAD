using Program.Models.Common;
using Program.Models.Subjects;

namespace Program.Models.Entities
{
    public class StudentsGroup : IOccupiable
    {
        protected List<Student> _students = new();
        public const int MinStudents = 10;
        public const int MaxStudents = 30;
        public event Action? OnDataChanged;
        private string _name;
        // complete subgroup system
        public string Name
        {
            get => _name;
            set {  _name = value; OnDataChanged?.Invoke(); }
        }
        private int _course;
        public int Course
        {
            get => _course;
            set { _course = value; OnDataChanged?.Invoke(); }
        }
        public bool IsBusy {  get; private set; }
        public int ActiveSubGroup { get; private set; }
        public IReadOnlyList<Student> Students => _students;
        //ActiveSubGroup switch
        //{
        //    1 => _students.Take(_students.Count / 2).ToList(),
        //    2 => _students.Skip(_students.Count / 2).ToList(),
        //    _ => _students
        //};
        //public IReadOnlyList<Student> AllStudents => _students;

        public StudentsGroup(string? name, int? course)
        {
            Name = name ?? "*GroupName*";
            Course = course ?? 1;
            IsBusy = false;
        }
        public string GetStatus()
        {
            return IsBusy ? "Busy" : "Available";
        }
        public string GetName()
        {
            return Name;
        }
        public List<Subgroup> TrySplit()
        {
            if (_students.Count < 20)
                return new List<Subgroup>();

            int mid = _students.Count / 2;
            return new List<Subgroup>()
            {
                new Subgroup(this, _students.Take(mid).ToList(), "A"),
                new Subgroup(this, _students.Skip(mid).ToList(), "B")
            };
        }
        // GetStudentsList must return lsit and not string
        // Check where GetStudentsList is using and provide changes
        public string GetStudentsList(bool? showAll = true)
        {
            List<Student> students = new();
            if (showAll == true) students = Students.ToList();
            else students = Students.ToList();
            if (!students.Any()) return "There are no students in group.";
            var names = students.Select(s => $"{s.FirstName} {s.LastName}");
            return string.Join("\n    ", names);
        }
        public void AddStudent(Student student)
        {
            if (_students.Count >= MaxStudents) throw new ArgumentOutOfRangeException(nameof(student), "Cannot add another student. Group is full!");
            if (student.Course != Course) throw new InvalidOperationException($"Student's course: {student.Course} doesn't match with group's course: {Course}.");
            _students.Add(student);
        }
        public void RemoveStudent(Student student)
        {
            if (!_students.Contains(student)) throw new InvalidOperationException("The student is not in this group.");
            _students.Remove(student);
        }
        public bool CanBeRemoved(out string errorMessage)
        {
            if (Students?.Any() == true)
            {
                errorMessage = $"Cannot remove group '{Name}' because it contains {Students.Count} students! Please, reassign or remove students individually first.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }
        public virtual void HandleStateChange(object? sender, bool state)
        {
            if (IsBusy != state)
            {
                IsBusy = state;
                foreach (var student in Students)
                    student.HandleStateChange(sender, state);
            }
        }
        public bool IsSubjectCompleted(Subject subject)
        {
            return Students.Any() && Students.All(s => s.Journal.IsSubjectCompleted(subject));
        }
        //public void HandleSubGroupChange(object? sender, int subGroup)
        //{
        //    if (ActiveSubGroup != subGroup) ActiveSubGroup = subGroup;
        //}
        public override string ToString()
        {
            return
                $"Name: {Name}\n" +
                $"Course: {Course}\n" +
                $"Status:\t{GetStatus()}\n";
        }
    }
    public class Subgroup : StudentsGroup
    {
        public StudentsGroup ParentGroup { get; }
        public Subgroup(StudentsGroup parent, List<Student> students, string subLetter)
            : base($"{parent.Name} ({subLetter})", parent.Course)
        {
            ParentGroup = parent;
            _students = students;
        }
        public override void HandleStateChange(object? sender, bool state)
        {
            ParentGroup.HandleStateChange(sender, state);
            base.HandleStateChange(sender, state);
        }
    }
}
