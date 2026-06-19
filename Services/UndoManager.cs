using WarehouseSystem.Controllers;
using WarehouseSystem.Models;

namespace WarehouseSystem.Services
{
    /// <summary>
    /// Паттерн «Снимок» (Memento). Хранит копию состояния номенклатуры, сотрудников
    /// и выдач на определённый момент времени.
    /// </summary>
    public class WarehouseMemento
    {
        public List<Product> Products { get; }
        public List<Employee> Employees { get; }
        public List<Issue> Issues { get; }
        public DateTime Timestamp { get; }

        public WarehouseMemento(IEnumerable<Product> products, IEnumerable<Employee> employees, IEnumerable<Issue> issues)
        {
            Products = products.Select(p => p.Clone()).ToList();
            Employees = employees.Select(e => e.Clone()).ToList();
            Issues = issues.Select(i => i.Clone()).ToList();
            Timestamp = DateTime.Now;
        }
    }

    /// <summary>Originator: создаёт и восстанавливает снимок состояния по контроллерам.</summary>
    public class WarehouseState
    {
        private readonly ProductController _products;
        private readonly EmployeeController _employees;
        private readonly IssueController _issues;

        public WarehouseState(ProductController products, EmployeeController employees, IssueController issues)
        {
            _products = products;
            _employees = employees;
            _issues = issues;
        }

        public WarehouseMemento Save() => new(_products.Products, _employees.Employees, _issues.Issues);

        public void Restore(WarehouseMemento memento)
        {
            _products.ReplaceAll(memento.Products);
            _employees.ReplaceAll(memento.Employees);
            _issues.ReplaceAll(memento.Issues);
        }
    }

    /// <summary>Caretaker: управляет историей снимков для операций отмены и повтора.</summary>
    public class UndoManager
    {
        private Stack<WarehouseMemento> _undo = new();
        private readonly Stack<WarehouseMemento> _redo = new();
        private readonly WarehouseState _state;
        private const int MaxHistory = 50;

        public UndoManager(WarehouseState state) => _state = state;

        public bool CanUndo => _undo.Count > 0;
        public bool CanRedo => _redo.Count > 0;

        /// <summary>Сохраняет текущее состояние перед изменением данных.</summary>
        public void SaveState()
        {
            _undo.Push(_state.Save());
            _redo.Clear();

            if (_undo.Count > MaxHistory)
            {
                var list = _undo.ToList();
                list.RemoveAt(list.Count - 1);
                list.Reverse();
                _undo = new Stack<WarehouseMemento>(list);
            }
        }

        public bool Undo()
        {
            if (_undo.Count == 0) return false;
            _redo.Push(_state.Save());
            _state.Restore(_undo.Pop());
            return true;
        }

        public bool Redo()
        {
            if (_redo.Count == 0) return false;
            _undo.Push(_state.Save());
            _state.Restore(_redo.Pop());
            return true;
        }
    }
}
