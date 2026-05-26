using Program.Models.Common;

namespace Program.Models.Entities
{
    public class Inventory
    {
        public event Action? OnInventoryChanged;
        private readonly List<EquipmentType> _items = new();
        private readonly int _maxCapacity;
        public Inventory(int capacity)
        {
            _maxCapacity = capacity;
        }
        public bool CanAdd(int amount) => (_items.Count + amount) <= _maxCapacity;
        public void AddItem(EquipmentType item, int amount = 1)
        {
            if (!CanAdd(amount)) throw new ArgumentOutOfRangeException(nameof(amount), "Cannot add item(s).");
            for (int i = 0; i < amount; i++)
            {
                _items.Add(item);
            }
            OnInventoryChanged?.Invoke();
        }
        public void RemoveItem(EquipmentType item)
        {
            if (!_items.Contains(item)) throw new InvalidOperationException("There isn't item to remove.");
            _items.Remove(item);
            OnInventoryChanged?.Invoke();
        }
        public bool HasItem(EquipmentType item)
        {
            return _items.Contains(item);
        }
        public List<EquipmentType> GetItems()
        {
            return _items;
        }
        public int GetItemCount(EquipmentType type)
        {
            return _items.Count(item => item == type);
        }
        public override string ToString()
        {
            if (!_items.Any()) return "Empty";

            var items = _items
                .GroupBy(item => item)
                .Select(group =>
                {
                    int count = group.Count();
                    string name = group.Key.ToString();

                    return count > 1 ? $"{name} (x{count})" : name;
                });

            return string.Join("\n\t", items);
        }
    }
}
