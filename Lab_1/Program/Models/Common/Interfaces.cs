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
        IEnumerable<StudentsGroup> GetEligibleGroups(IEnumerable<StudentsGroup> allGroups);

        void UpdateAdmissionStatus(StudentsGroup group, Subject subject);
    }
}
