using System.Text.Json.Serialization;

namespace WarehouseSystem.Models
{
    /// <summary>Сотрудник — получатель товарно-материальных ценностей со склада.</summary>
    public class Employee
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string TabNumber { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }
        public bool IsActive { get; set; } = true;
        public decimal TotalDebt { get; set; }

        [JsonIgnore]
        public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();

        public Employee Clone() => (Employee)MemberwiseClone();

        public override string ToString() => FullName;
    }
}
