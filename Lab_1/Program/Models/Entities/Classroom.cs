using Program.Models.Common;

namespace Program.Models.Entities
{
    public class Classroom : IOccupiable, IHasInventory
    {
        public event Action? OnDataChanged;
        public int Id { get; private set; }
        public bool IsBusy { get; private set; }
        private RoomType _type;
        public RoomType Type
        {
            get => _type;
            set { _type = value;  OnDataChanged?.Invoke(); }
        }
        public Inventory Inventory { get; }
        public const int DefaultMaxCapacity = 100;
        public int MaxCapacity { get; }

        public Classroom(int id, RoomType? type, int? invCapacity = DefaultMaxCapacity)
        {
            Id = id;
            Type = type ?? RoomType.LectureHall;
            IsBusy = false;
            MaxCapacity = invCapacity ?? DefaultMaxCapacity;
            Inventory = new Inventory(MaxCapacity);
            Inventory.OnInventoryChanged += () => OnDataChanged?.Invoke();
        }
        public string GetStatus()
        {
            return IsBusy ? "Busy" : "Available";
        }
        public string GetName()
        {
            return $"{Id} {Type}";
        }
        public void HandleStateChange(object? sender, bool state)
        {
            if (IsBusy != state) IsBusy = state;
        }
        public override string ToString()
        {
            return 
                $"Id: {Id}\n" +
                $"Type: {Type}\n" +
                $"Status: {GetStatus()}\n" +
                $"Inventory:\n\t{Inventory.ToString()}\n";
        }
    }
}
