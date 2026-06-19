using System.ComponentModel;
using WarehouseSystem.Models;
using WarehouseSystem.Services;

namespace WarehouseSystem.Controllers
{
    /// <summary>
    /// Контроллер выдачи товаров. Координирует работу контроллеров товаров и сотрудников:
    /// при выдаче уменьшает доступный остаток, при возврате — начисляет штраф за просрочку.
    /// </summary>
    public class IssueController
    {
        private readonly BindingList<Issue> _issues = new();
        private readonly DataService _dataService;
        private readonly ProductController _productController;
        private readonly EmployeeController _employeeController;
        private int _nextId = 1;

        public event EventHandler DataChanged;
        public event EventHandler<string> StatusChanged;

        public IssueController(DataService dataService, ProductController productController, EmployeeController employeeController)
        {
            _dataService = dataService;
            _productController = productController;
            _employeeController = employeeController;
            LoadData();
        }

        public BindingList<Issue> Issues => _issues;

        private void LoadData()
        {
            var loaded = _dataService.LoadIssues();
            _issues.Clear();
            foreach (var issue in loaded) _issues.Add(issue);
            _nextId = _issues.Any() ? _issues.Max(i => i.Id) + 1 : 1;
        }

        public bool IssueProduct(int productId, int employeeId, int quantity = 1, int days = 14)
        {
            var product = _productController.GetById(productId);
            var employee = _employeeController.GetById(employeeId);
            if (product == null || employee == null) return false;
            if (!_productController.CanIssue(productId, quantity))
            {
                OnStatusChanged($"Товара «{product.Name}» недостаточно для выдачи.");
                return false;
            }

            var issue = new Issue
            {
                Id = _nextId++,
                ProductId = productId,
                EmployeeId = employeeId,
                ProductName = product.Name,
                EmployeeName = employee.FullName,
                Quantity = quantity,
                IssueDate = DateTime.Today,
                DueDate = DateTime.Today.AddDays(days),
                IsReturned = false
            };
            _issues.Add(issue);
            _productController.IssueProduct(productId, quantity);
            Save();
            OnStatusChanged($"Товар «{product.Name}» выдан сотруднику {employee.FullName}.");
            OnDataChanged();
            return true;
        }

        public void ReturnProduct(int issueId)
        {
            var issue = _issues.FirstOrDefault(i => i.Id == issueId);
            if (issue == null || issue.IsReturned) return;

            issue.ReturnDate = DateTime.Today;
            issue.Penalty = issue.CalculatePenalty();
            issue.IsReturned = true;
            _productController.ReturnProduct(issue.ProductId, issue.Quantity);

            if (issue.Penalty > 0)
            {
                var employee = _employeeController.GetById(issue.EmployeeId);
                if (employee != null)
                {
                    employee.TotalDebt += issue.Penalty;
                    _employeeController.UpdateEmployee(employee);
                }
            }

            Save();
            OnStatusChanged($"Товар «{issue.ProductName}» возвращён. Штраф: {issue.Penalty:C}.");
            OnDataChanged();
        }

        public List<Issue> GetOverdueIssues() => _issues.Where(i => i.IsOverdue).ToList();

        public void ReplaceAll(IEnumerable<Issue> issues)
        {
            _issues.Clear();
            foreach (var issue in issues) _issues.Add(issue);
            _nextId = _issues.Any() ? _issues.Max(i => i.Id) + 1 : 1;
            Save();
            OnDataChanged();
        }

        private void Save() => _dataService.SaveIssues(_issues.ToList());

        protected virtual void OnDataChanged() => DataChanged?.Invoke(this, EventArgs.Empty);
        protected virtual void OnStatusChanged(string message) => StatusChanged?.Invoke(this, message);
    }
}
