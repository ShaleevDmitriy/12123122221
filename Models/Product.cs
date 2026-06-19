using System.Text.Json.Serialization;

namespace WarehouseSystem.Models
{
    /// <summary>Товар — основная сущность номенклатуры склада.</summary>
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Article { get; set; } = string.Empty;
        public Category Category { get; set; }
        public string Unit { get; set; } = "шт";
        public decimal Price { get; set; }
        public string Location { get; set; } = string.Empty;
        public string Supplier { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public ProductStatus Status { get; set; }
        public int TotalQuantity { get; set; }
        public int AvailableQuantity { get; set; }
        public int MinQuantity { get; set; }
        public DateTime AddedDate { get; set; }

        [JsonIgnore]
        public bool IsAvailable => AvailableQuantity > 0;

        [JsonIgnore]
        public bool IsLowStock => AvailableQuantity <= MinQuantity;

        public Product Clone() => (Product)MemberwiseClone();

        public override string ToString() => $"{Name} ({Article})";
    }
}
