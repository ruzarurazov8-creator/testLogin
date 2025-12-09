// Модуль 4: Интерфейс репозитория (абстракция)

using MyFirstApi.Models;

namespace MyFirstApi.Repositories
{
    /// <summary>
    /// Интерфейс для работы с продуктами
    /// Зачем интерфейс?
    /// - Слабое связывание (контроллер не зависит от конкретной реализации)
    /// - Легко тестировать (можем создать FakeProductRepository)
    /// - Легко менять источник данных (с SQLite на PostgreSQL или MongoDB)
    /// </summary>
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task<Product> CreateAsync(Product product);
        Task<bool> UpdateAsync(Product product);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
