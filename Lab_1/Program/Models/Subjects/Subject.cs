using Program.Models.Common;

namespace Program.Models.Subjects
{
    public class Subject
    {
        public string Name { get; }
        public RoomType RequiredRoomType { get; init; }
        public List<int> AllowedCourses { get; init; } = new();
        public List<ActivityType> AllowedActivities { get; init; } = new();
        public List<EquipmentType> RequiredEquipment { get; init; } = new();
        public Dictionary<ActivityType, int> RequiredActivities { get; init; } = new();
       
        public Subject(string name)
        {
            Name = name;
        }
        public override string ToString()
        {
            return Name;
        }
    }
}
