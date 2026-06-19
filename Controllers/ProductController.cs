using System.ComponentModel;
using WarehouseSystem.Models;
using WarehouseSystem.Services;

namespace WarehouseSystem.Controllers
{
    /// <summary>
    /// Контроллер номенклатуры товаров. Реализует CRUD-операции и выступает субъектом
    /// в паттерне «Наблюдатель»: уведомляет представление через события.
    /// </summary>
    public class ProductController
    {
        private readonly BindingList<Product> _products = new();
        private readonly DataService _dataService;
        private int _nextId = 1;

        public event EventHandler DataChanged;
        public event EventHandler<string> StatusChanged;

        public ProductController(DataService dataService)
        {
            _dataService = dataService;
            LoadData();
        }

        public BindingList<Product> Products => _products;

        private void LoadData()
        {
            var loaded = _dataService.LoadProducts();
            _products.Clear();
            foreach (var product in loaded) _products.Add(product);
            _nextId = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;
        }

        public void AddProduct(Product product)
        {
            product.Id = _nextId++;
            product.AddedDate = DateTime.Now;
            UpdateStatus(product);
            _products.Add(product);
            Save();
            OnStatusChanged($"Добавлен товар: {product.Name}");
            OnDataChanged();
        }

        public void UpdateProduct(Product product)
        {
            var index = _products.ToList().FindIndex(p => p.Id == product.Id);
            if (index >= 0)
            {
                UpdateStatus(product);
                _products[index] = product;
                Save();
                OnStatusChanged($"Обновлён товар: {product.Name}");
                OnDataChanged();
            }
        }

        public void DeleteProduct(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                _products.Remove(product);
                Save();
                OnStatusChanged($"Удалён товар: {product.Name}");
                OnDataChanged();
            }
        }

        public Product GetById(int id) => _products.FirstOrDefault(p => p.Id == id);

        public List<Product> SearchProducts(string searchText, Category? category = null, bool? availableOnly = null)
        {
            var context = new ProductFilterContext();
            if (!string.IsNullOrWhiteSpace(searchText)) context.AddFilter(new SearchTextFilter(searchText));
            if (category.HasValue) context.AddFilter(new CategoryFilter(category.Value));
            if (availableOnly == true) context.AddFilter(new AvailabilityFilter());
            return context.ApplyFilters(_products).ToList();
        }

        public bool CanIssue(int productId, int quantity) => GetById(productId)?.AvailableQuantity >= quantity;

        public void IssueProduct(int productId, int quantity)
        {
            var product = GetById(productId);
            if (product != null && product.AvailableQuantity >= quantity)
            {
                product.AvailableQuantity -= quantity;
                UpdateStatus(product);
                Save();
                OnDataChanged();
            }
        }

        public void ReturnProduct(int productId, int quantity)
        {
            var product = GetById(productId);
            if (product != null)
            {
                product.AvailableQuantity = Math.Min(product.AvailableQuantity + quantity, product.TotalQuantity);
                UpdateStatus(product);
                Save();
                OnDataChanged();
            }
        }

        /// <summary>Полностью заменяет коллекцию (используется при отмене/повторе операций).</summary>
        public void ReplaceAll(IEnumerable<Product> products)
        {
            _products.Clear();
            foreach (var product in products) _products.Add(product);
            _nextId = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;
            Save();
            OnDataChanged();
        }

        private static void UpdateStatus(Product product)
        {
            if (product.Status == ProductStatus.WrittenOff) return;
            if (product.AvailableQuantity <= 0) product.Status = ProductStatus.OutOfStock;
            else if (product.AvailableQuantity <= product.MinQuantity) product.Status = ProductStatus.LowStock;
            else product.Status = ProductStatus.Available;
        }

        private void Save() => _dataService.SaveProducts(_products.ToList());

        protected virtual void OnDataChanged() => DataChanged?.Invoke(this, EventArgs.Empty);
        protected virtual void OnStatusChanged(string message) => StatusChanged?.Invoke(this, message);
    }
}
