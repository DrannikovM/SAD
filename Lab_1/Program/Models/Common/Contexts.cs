using Program.Models.Entities;
using Program.Models.Subjects;

namespace Program.Models.Common
{
    public class LessonContext
    {
        public event Action? OnDataChanged;
        private Classroom? _room;
        private StudentsGroup? _group;
        private Teacher? _teacher;
        private Subject? _subject;
        private ActivityType? _activity;
        public Classroom? Room { get => _room; set { _room = value; OnDataChanged?.Invoke(); } }
        public StudentsGroup? Group { get => _group; set { _group = value; OnDataChanged?.Invoke(); } }
        public Teacher? Teacher { get => _teacher; set { _teacher = value; OnDataChanged?.Invoke(); } }
        public Subject? Subject { get => _subject; set { _subject = value; OnDataChanged?.Invoke(); } }
        public ActivityType? Activity { get => _activity; set { _activity = value; OnDataChanged?.Invoke(); } }
        public bool IsReady => Room != null && Teacher != null && Group != null && Subject != null;
        //public IEnumerable<IOccupiable> GetAllParticipants()
        //{
        //    yield return Room;
        //    yield return Group;
        //    yield return Teacher;
        //}
        public IEnumerable<IOccupiable> GetParticipants()
        {
            yield return Teacher;
            yield return Group;
            yield return Room;
        }
        public override string ToString()
        {
            return
                $"Classroom:\t{(Room != null ? $"{Room.Id} {Room.Type}" : "*Blank*")}\n" +
                $"Group:\t\t{Group?.Name ?? "*Blank*"}\n" +
                $"Teacher:\t{(Teacher != null ? $"{Teacher.FirstName} {Teacher.LastName}" : "*Blank*")}\n" +
                $"Subject:\t{Subject?.Name ?? "*Blank*"}\n" +
                $"Activity:\t{Activity?.ToString() ?? "*Blank*"}\n";
        }
    }
}
