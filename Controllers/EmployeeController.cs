using System.ComponentModel;
using WarehouseSystem.Models;
using WarehouseSystem.Services;

namespace WarehouseSystem.Controllers
{
    /// <summary>Контроллер сотрудников: CRUD-операции и уведомления представления.</summary>
    public class EmployeeController
    {
        private readonly BindingList<Employee> _employees = new();
        private readonly DataService _dataService;
        private int _nextId = 1;

        public event EventHandler DataChanged;
        public event EventHandler<string> StatusChanged;

        public EmployeeController(DataService dataService)
        {
            _dataService = dataService;
            LoadData();
        }

        public BindingList<Employee> Employees => _employees;

        private void LoadData()
        {
            var loaded = _dataService.LoadEmployees();
            _employees.Clear();
            foreach (var employee in loaded) _employees.Add(employee);
            _nextId = _employees.Any() ? _employees.Max(e => e.Id) + 1 : 1;
        }

        public void AddEmployee(Employee employee)
        {
            employee.Id = _nextId++;
            if (employee.HireDate == default) employee.HireDate = DateTime.Now;
            _employees.Add(employee);
            Save();
            OnStatusChanged($"Добавлен сотрудник: {employee.FullName}");
            OnDataChanged();
        }

        public void UpdateEmployee(Employee employee)
        {
            var index = _employees.ToList().FindIndex(e => e.Id == employee.Id);
            if (index >= 0)
            {
                _employees[index] = employee;
                Save();
                OnStatusChanged($"Обновлён сотрудник: {employee.FullName}");
                OnDataChanged();
            }
        }

        public void DeleteEmployee(int id)
        {
            var employee = _employees.FirstOrDefault(e => e.Id == id);
            if (employee != null)
            {
                _employees.Remove(employee);
                Save();
                OnStatusChanged($"Удалён сотрудник: {employee.FullName}");
                OnDataChanged();
            }
        }

        public Employee GetById(int id) => _employees.FirstOrDefault(e => e.Id == id);

        public List<Employee> GetDebtors() => _employees.Where(e => e.TotalDebt > 0).ToList();

        public void ReplaceAll(IEnumerable<Employee> employees)
        {
            _employees.Clear();
            foreach (var employee in employees) _employees.Add(employee);
            _nextId = _employees.Any() ? _employees.Max(e => e.Id) + 1 : 1;
            Save();
            OnDataChanged();
        }

        private void Save() => _dataService.SaveEmployees(_employees.ToList());

        protected virtual void OnDataChanged() => DataChanged?.Invoke(this, EventArgs.Empty);
        protected virtual void OnStatusChanged(string message) => StatusChanged?.Invoke(this, message);
    }
}
