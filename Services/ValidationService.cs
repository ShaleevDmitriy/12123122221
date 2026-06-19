using System.Text.RegularExpressions;
using WarehouseSystem.Models;

namespace WarehouseSystem.Services
{
    /// <summary>Проверка корректности данных моделей перед сохранением.</summary>
    public static class ValidationService
    {
        public static List<string> ValidateProduct(Product product)
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(product.Name))
                errors.Add("Не указано наименование товара.");
            if (string.IsNullOrWhiteSpace(product.Article))
                errors.Add("Не указан артикул товара.");
            if (product.Price < 0)
                errors.Add("Цена не может быть отрицательной.");
            if (product.TotalQuantity < 0)
                errors.Add("Общее количество не может быть отрицательным.");
            if (product.AvailableQuantity < 0 || product.AvailableQuantity > product.TotalQuantity)
                errors.Add("Доступное количество не может превышать общее количество.");
            if (product.MinQuantity < 0)
                errors.Add("Минимальный остаток не может быть отрицательным.");
            return errors;
        }

        public static List<string> ValidateEmployee(Employee employee)
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(employee.LastName))
                errors.Add("Не указана фамилия сотрудника.");
            if (string.IsNullOrWhiteSpace(employee.FirstName))
                errors.Add("Не указано имя сотрудника.");
            if (!string.IsNullOrWhiteSpace(employee.Email) && !IsValidEmail(employee.Email))
                errors.Add("Некорректный адрес электронной почты.");
            return errors;
        }

        public static bool IsValidEmail(string email)
            => Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    }
}
