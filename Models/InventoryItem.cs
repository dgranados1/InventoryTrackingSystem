
using InventoryTrackingSystem.Interfaces;

namespace InventoryTrackingSystem.Models
{
    public abstract class InventoryItem : IInventoryDisplay
    {
        public int ID { get; set; }

        public string Name { get; set; }

        public InventoryItem(int id, string name)
        {
            ID = id;
            Name = name;
        }

        public abstract string GetDetails();
    }
}