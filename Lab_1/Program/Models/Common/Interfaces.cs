using Program.Models.Entities;
using Program.Models.Subjects;

namespace Program.Models.Common
{
    public interface IOccupiable
    {
        bool IsBusy { get; }
        public string GetStatus();
        public string GetName();
        public void HandleStateChange(object? sender, bool state);
    }
    public interface IHasInventory
    {
        Inventory Inventory { get; }
        int MaxCapacity { get; }
    }
    public interface ILessonActivityHandler
    {
        public IEnumerable<StudentsGroup> GetEligibleGroups(IEnumerable<StudentsGroup> allGroups)
        {
            return allGroups.SelectMany(g =>
            {
                if (g.Students.Count >= StudentsGroup.MinStudents)
                    return new List<StudentsGroup>() { g };
                return Enumerable.Empty<StudentsGroup>();
            });
        }
        void UpdateAdmissionStatus(StudentsGroup group, Subject subject)
        {
            foreach (var student in group.Students)
            {
                student.HandleAdmissionChange(this, true);
            }
        }
    }
}
