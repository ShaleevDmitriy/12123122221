using System.Data;
using WarehouseSystem.Controllers;
using WarehouseSystem.Models;

namespace WarehouseSystem.Services
{
    /// <summary>
    /// Формирует наборы данных (DataTable) для отчётов и сохраняет их в файл
    /// через фабрику отчётов <see cref="ReportFactory"/>.
    /// </summary>
    public class ExportService
    {
        private readonly ProductController _products;
        private readonly EmployeeController _employees;
        private readonly IssueController _issues;

        public ExportService(ProductController products, EmployeeController employees, IssueController issues)
        {
            _products = products;
            _employees = employees;
            _issues = issues;
        }

        public DataTable BuildProductsTable()
        {
            var table = NewTable("ID", "Наименование", "Артикул", "Категория", "Ед.", "Цена", "Всего", "Доступно", "Мин.", "Статус");
            foreach (var p in _products.Products)
                table.Rows.Add(p.Id, p.Name, p.Article, p.Category, p.Unit,
                    p.Price.ToString("0.00"), p.TotalQuantity, p.AvailableQuantity, p.MinQuantity, p.Status);
            return table;
        }

        public DataTable BuildEmployeesTable()
        {
            var table = NewTable("ID", "ФИО", "Должность", "Подразделение", "Телефон", "Email", "Задолженность", "Активен");
            foreach (var e in _employees.Employees)
                table.Rows.Add(e.Id, e.FullName, e.Position, e.Department, e.Phone, e.Email,
                    e.TotalDebt.ToString("0.00"), e.IsActive ? "да" : "нет");
            return table;
        }

        public DataTable BuildIssuesTable()
        {
            var table = NewTable("ID", "Товар", "Сотрудник", "Кол-во", "Дата выдачи", "Срок возврата", "Возвращено", "Штраф");
            foreach (var i in _issues.Issues)
                table.Rows.Add(i.Id, i.ProductName, i.EmployeeName, i.Quantity,
                    i.IssueDate.ToString("dd.MM.yyyy"), i.DueDate.ToString("dd.MM.yyyy"),
                    i.IsReturned ? "да" : "нет", i.Penalty.ToString("0.00"));
            return table;
        }

        public void Export(DataTable data, string format, string filePath, string title)
        {
            var report = ReportFactory.CreateReport(format);
            report.Generate(data, filePath, title);
            Logger.LogInfo($"Сформирован отчёт «{title}» в формате {format}: {filePath}");
        }

        private static DataTable NewTable(params string[] columns)
        {
            var table = new DataTable();
            foreach (var name in columns) table.Columns.Add(name);
            return table;
        }
    }
}
