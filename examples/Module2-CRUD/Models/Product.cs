// Модуль 2: Модель данных (DTO - Data Transfer Object)

namespace MyFirstApi.Models
{
    /// <summary>
    /// Модель продукта
    /// </summary>
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }
}
