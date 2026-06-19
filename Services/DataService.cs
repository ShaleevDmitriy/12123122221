using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using WarehouseSystem.Models;

namespace WarehouseSystem.Services
{
    /// <summary>
    /// Сервис хранения данных. Отвечает за сериализацию и десериализацию
    /// коллекций предметной области в JSON-файлы каталога Data.
    /// </summary>
    public class DataService
    {
        private readonly string _dataDir;
        private readonly JsonSerializerOptions _options;

        public DataService()
        {
            _dataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            Directory.CreateDirectory(_dataDir);

            _options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                Converters = { new JsonStringEnumConverter() }
            };
        }

        private string PathFor(string name) => Path.Combine(_dataDir, name);

        public bool HasData() => File.Exists(PathFor("products.json"));

        // ----- Товары -----
        public List<Product> LoadProducts() => Load<Product>("products.json");
        public void SaveProducts(List<Product> products) => Save("products.json", products);

        // ----- Сотрудники -----
        public List<Employee> LoadEmployees() => Load<Employee>("employees.json");
        public void SaveEmployees(List<Employee> employees) => Save("employees.json", employees);

        // ----- Выдачи -----
        public List<Issue> LoadIssues() => Load<Issue>("issues.json");
        public void SaveIssues(List<Issue> issues) => Save("issues.json", issues);

        // ----- Пользователи -----
        public List<User> LoadUsers() => Load<User>("users.json");
        public void SaveUsers(List<User> users) => Save("users.json", users);

        private List<T> Load<T>(string fileName)
        {
            var path = PathFor(fileName);
            if (!File.Exists(path)) return new List<T>();

            try
            {
                var json = File.ReadAllText(path);
                return JsonSerializer.Deserialize<List<T>>(json, _options) ?? new List<T>();
            }
            catch (Exception ex)
            {
                Logger.LogError($"Ошибка чтения {fileName}", ex);
                return new List<T>();
            }
        }

        private void Save<T>(string fileName, List<T> items)
        {
            try
            {
                var json = JsonSerializer.Serialize(items, _options);
                File.WriteAllText(PathFor(fileName), json);
            }
            catch (Exception ex)
            {
                Logger.LogError($"Ошибка записи {fileName}", ex);
            }
        }

        /// <summary>Заполняет хранилище демонстрационными данными при первом запуске.</summary>
        public void InitializeSampleData()
        {
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Перфоратор Bosch GBH 2-26", Article = "TL-0001", Category = Category.Tools, Unit = "шт", Price = 12500, Location = "Стеллаж A-1", Supplier = "ООО «СтройИнструмент»", Description = "Перфоратор SDS-plus, 800 Вт.", Status = ProductStatus.Available, TotalQuantity = 5, AvailableQuantity = 3, MinQuantity = 2, AddedDate = DateTime.Now.AddYears(-1) },
                new Product { Id = 2, Name = "Ноутбук Lenovo ThinkPad E14", Article = "EL-0007", Category = Category.Electronics, Unit = "шт", Price = 78900, Location = "Сейф B-3", Supplier = "АО «ТехноПоставка»", Description = "Корпоративный ноутбук, 16 ГБ ОЗУ.", Status = ProductStatus.Available, TotalQuantity = 10, AvailableQuantity = 6, MinQuantity = 3, AddedDate = DateTime.Now.AddMonths(-8) },
                new Product { Id = 3, Name = "Кабель UTP cat.5e", Article = "MT-0042", Category = Category.Materials, Unit = "м", Price = 28, Location = "Стеллаж C-2", Supplier = "ООО «СетьСнаб»", Description = "Витая пара, бухта 305 м.", Status = ProductStatus.Available, TotalQuantity = 1000, AvailableQuantity = 640, MinQuantity = 100, AddedDate = DateTime.Now.AddMonths(-5) },
                new Product { Id = 4, Name = "Кресло офисное Бюрократ", Article = "FR-0015", Category = Category.Furniture, Unit = "шт", Price = 9300, Location = "Зона D", Supplier = "ООО «МебельОпт»", Description = "Кресло руководителя, экокожа.", Status = ProductStatus.Available, TotalQuantity = 8, AvailableQuantity = 2, MinQuantity = 2, AddedDate = DateTime.Now.AddMonths(-3) },
                new Product { Id = 5, Name = "Бумага офисная SvetoCopy А4", Article = "ST-0100", Category = Category.Stationery, Unit = "упак", Price = 410, Location = "Стеллаж C-5", Supplier = "ООО «КанцТорг»", Description = "Бумага 80 г/м², 500 листов.", Status = ProductStatus.Available, TotalQuantity = 200, AvailableQuantity = 35, MinQuantity = 40, AddedDate = DateTime.Now.AddMonths(-2) },
                new Product { Id = 6, Name = "Шуруповёрт Makita DF333D", Article = "TL-0009", Category = Category.Tools, Unit = "шт", Price = 8700, Location = "Стеллаж A-2", Supplier = "ООО «СтройИнструмент»", Description = "Аккумуляторный, 12 В.", Status = ProductStatus.Available, TotalQuantity = 6, AvailableQuantity = 6, MinQuantity = 2, AddedDate = DateTime.Now.AddMonths(-6) }
            };

            var employees = new List<Employee>
            {
                new Employee { Id = 1, LastName = "Иванов", FirstName = "Иван", MiddleName = "Иванович", Position = "Инженер", Department = "Отдел ИТиБ", Phone = "+7 (900) 111-22-33", Email = "ivanov@example.com", TabNumber = "0101", HireDate = DateTime.Now.AddYears(-3), IsActive = true, TotalDebt = 0 },
                new Employee { Id = 2, LastName = "Петрова", FirstName = "Мария", MiddleName = "Сергеевна", Position = "Системный администратор", Department = "Отдел ИТиБ", Phone = "+7 (900) 222-33-44", Email = "petrova@example.com", TabNumber = "0102", HireDate = DateTime.Now.AddYears(-2), IsActive = true, TotalDebt = 0 },
                new Employee { Id = 3, LastName = "Сидоров", FirstName = "Алексей", MiddleName = "Павлович", Position = "Техник", Department = "Хозяйственный отдел", Phone = "+7 (900) 333-44-55", Email = "sidorov@example.com", TabNumber = "0205", HireDate = DateTime.Now.AddYears(-1), IsActive = true, TotalDebt = 0 }
            };

            var issues = new List<Issue>
            {
                new Issue { Id = 1, ProductId = 1, EmployeeId = 1, ProductName = "Перфоратор Bosch GBH 2-26", EmployeeName = "Иванов Иван Иванович", Quantity = 1, IssueDate = DateTime.Today.AddDays(-20), DueDate = DateTime.Today.AddDays(-6), IsReturned = false, Penalty = 0 },
                new Issue { Id = 2, ProductId = 2, EmployeeId = 2, ProductName = "Ноутбук Lenovo ThinkPad E14", EmployeeName = "Петрова Мария Сергеевна", Quantity = 1, IssueDate = DateTime.Today.AddDays(-5), DueDate = DateTime.Today.AddDays(25), IsReturned = false, Penalty = 0 }
            };

            var users = new List<User>
            {
                new User { Id = 1, Login = "admin", PasswordHash = AuthService.HashPassword("admin"), Role = UserRole.Admin, CreatedAt = DateTime.Now },
                new User { Id = 2, Login = "storekeeper", PasswordHash = AuthService.HashPassword("123456"), Role = UserRole.Storekeeper, CreatedAt = DateTime.Now }
            };

            SaveProducts(products);
            SaveEmployees(employees);
            SaveIssues(issues);
            SaveUsers(users);
            Logger.LogInfo("Демонстрационные данные инициализированы.");
        }
    }
}
