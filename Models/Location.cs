
namespace InventoryTrackingSystem.Models
{
    public class Location : InventoryItem
    {
        public string Address { get; set; }

        public string Type { get; set; }

        public Location(
            int id,
            string name,
            string address,
            string type)
            : base(id, name)
        {
            Address = address;
            Type = type;
        }

        public override string GetDetails()
        {
            return Name + " - " + Type +
                   " - " + Address;
        }
    }
}
