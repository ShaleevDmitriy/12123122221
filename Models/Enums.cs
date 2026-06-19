namespace WarehouseSystem.Models
{
    /// <summary>Состояние товара на складе.</summary>
    public enum ProductStatus
    {
        Available,
        LowStock,
        OutOfStock,
        WrittenOff
    }

    /// <summary>Категория товара (товарной номенклатуры).</summary>
    public enum Category
    {
        Tools,
        Equipment,
        Materials,
        Electronics,
        Furniture,
        Stationery,
        Other
    }

    /// <summary>Роль пользователя системы.</summary>
    public enum UserRole
    {
        Admin,
        Storekeeper,
        Viewer
    }
}
