
namespace InventoryTrackingSystem.Models
{
    public class Product : InventoryItem
    {
        public string Description { get; set; }

        public string Category { get; set; }

        public decimal UnitPrice { get; set; }

        public Product(
            int id,
            string name,
            string description,
            string category,
            decimal unitPrice)
            : base(id, name)
        {
            Description = description;
            Category = category;
            UnitPrice = unitPrice;
        }

        public override string GetDetails()
        {
            return Name + " - " + Category +
                   " - $" + UnitPrice.ToString("F2");
        }
    }
}