// Модуль 5: Модель с валидацией (Data Annotations)

using System.ComponentModel.DataAnnotations;

namespace MyFirstApi.Models
{
    /// <summary>
    /// Модель продукта с атрибутами валидации
    /// </summary>
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, 999999.99, ErrorMessage = "Price must be between 0.01 and 999999.99")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Stock cannot be negative")]
        public int Stock { get; set; }
    }
}

/* Популярные атрибуты валидации:
 * 
 * [Required] - поле обязательно
 * [StringLength(max, MinimumLength = min)] - ограничение длины строки
 * [Range(min, max)] - диапазон чисел
 * [EmailAddress] - проверка email
 * [Phone] - проверка телефона
 * [Url] - проверка URL
 * [RegularExpression("regex")] - проверка regex
 * [Compare("OtherProperty")] - сравнение с другим полем
 * [CreditCard] - проверка номера кредитной карты
 * [MinLength(n)] - минимальная длина коллекции
 * [MaxLength(n)] - максимальная длина коллекции
 */
