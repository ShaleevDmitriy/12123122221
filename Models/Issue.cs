using System.Text.Json.Serialization;

namespace WarehouseSystem.Models
{
    /// <summary>Запись о выдаче товара сотруднику со склада.</summary>
    public class Issue
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int EmployeeId { get; set; }
        public int Quantity { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal Penalty { get; set; }
        public bool IsReturned { get; set; }
        public string Notes { get; set; } = string.Empty;

        // Денормализованные поля для отображения в таблице (заполняются контроллером).
        public string ProductName { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;

        [JsonIgnore]
        public bool IsOverdue => !IsReturned && DateTime.Today > DueDate;

        [JsonIgnore]
        public int DaysOverdue => IsOverdue ? (DateTime.Today - DueDate).Days : 0;

        /// <summary>Штраф из расчёта 50 рублей за каждый день просрочки возврата.</summary>
        public decimal CalculatePenalty()
        {
            if (IsReturned) return Penalty;
            if (!IsOverdue) return 0;
            return DaysOverdue * 50m;
        }

        public Issue Clone() => (Issue)MemberwiseClone();
    }
}
