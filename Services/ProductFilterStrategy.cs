using WarehouseSystem.Models;

namespace WarehouseSystem.Services
{
    /// <summary>
    /// Паттерн «Стратегия». Каждая стратегия инкапсулирует один критерий
    /// фильтрации номенклатуры товаров; контекст объединяет произвольный набор стратегий.
    /// </summary>
    public interface IProductFilter
    {
        IEnumerable<Product> Filter(IEnumerable<Product> products);
        string Description { get; }
    }

    /// <summary>Фильтр по подстроке в наименовании, артикуле или поставщике.</summary>
    public class SearchTextFilter : IProductFilter
    {
        private readonly string _text;
        public SearchTextFilter(string text) => _text = (text ?? string.Empty).ToLowerInvariant();

        public IEnumerable<Product> Filter(IEnumerable<Product> products)
        {
            if (string.IsNullOrWhiteSpace(_text)) return products;
            return products.Where(p =>
                p.Name.ToLowerInvariant().Contains(_text) ||
                p.Article.ToLowerInvariant().Contains(_text) ||
                p.Supplier.ToLowerInvariant().Contains(_text));
        }

        public string Description => $"Поиск: \"{_text}\"";
    }

    /// <summary>Фильтр по категории товара.</summary>
    public class CategoryFilter : IProductFilter
    {
        private readonly Category _category;
        public CategoryFilter(Category category) => _category = category;

        public IEnumerable<Product> Filter(IEnumerable<Product> products) => products.Where(p => p.Category == _category);

        public string Description => $"Категория: {_category}";
    }

    /// <summary>Фильтр «только товары в наличии».</summary>
    public class AvailabilityFilter : IProductFilter
    {
        public IEnumerable<Product> Filter(IEnumerable<Product> products) => products.Where(p => p.IsAvailable);
        public string Description => "Только в наличии";
    }

    /// <summary>Контекст фильтрации: применяет последовательность стратегий.</summary>
    public class ProductFilterContext
    {
        private readonly List<IProductFilter> _filters = new();

        public void AddFilter(IProductFilter filter) => _filters.Add(filter);

        public void ClearFilters() => _filters.Clear();

        public IEnumerable<Product> ApplyFilters(IEnumerable<Product> products)
        {
            var result = products;
            foreach (var filter in _filters)
                result = filter.Filter(result);
            return result;
        }

        public string GetFilterDescription()
            => _filters.Count == 0 ? "Без фильтров" : string.Join(" + ", _filters.Select(f => f.Description));
    }
}
