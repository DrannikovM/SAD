using Program.Models.Common;

namespace Program.Models.Entities
{
    public abstract class Person : IHasInventory
    {
        public event Action? OnDataChanged;
        public int Id { get; private set; }
        private string _firstName;
        public string FirstName { get => _firstName; set { _firstName = value; OnDataChanged?.Invoke(); } }
        private string _lastName;
        public string LastName { get => _lastName; set { _lastName = value; OnDataChanged?.Invoke(); } }
        public Inventory Inventory { get; }
        public const int DefaultMaxCapacity = 5;
        public int MaxCapacity { get; }

        public Person(int id, string? firstName, string? lastName, int? invCapacity = DefaultMaxCapacity)
        {
            Id = id;
            FirstName = firstName ?? "*Name*";
            LastName = lastName ?? "*Surname*";
            MaxCapacity = invCapacity ?? DefaultMaxCapacity;
            Inventory = new Inventory(MaxCapacity);
            Inventory.OnInventoryChanged += () => OnDataChanged?.Invoke();
        }
        protected void NotifyDataChanged()
        {
            OnDataChanged?.Invoke();
        }
    }
}
