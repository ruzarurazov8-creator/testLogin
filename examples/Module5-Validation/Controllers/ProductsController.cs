// Модуль 5: Контроллер с валидацией и XML-документацией

using Microsoft.AspNetCore.Mvc;
using MyFirstApi.Models;
using MyFirstApi.Repositories;

namespace MyFirstApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _repository;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(IProductRepository repository, ILogger<ProductsController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        /// <summary>
        /// Получить все продукты
        /// </summary>
        /// <returns>Список всех продуктов</returns>
        /// <response code="200">Возвращает список продуктов</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<Product>))]
        public async Task<ActionResult<IEnumerable<Product>>> GetAll()
        {
            _logger.LogInformation("Getting all products");
            var products = await _repository.GetAllAsync();
            return Ok(products);
        }

        /// <summary>
        /// Получить продукт по ID
        /// </summary>
        /// <param name="id">ID продукта</param>
        /// <returns>Продукт с указанным ID</returns>
        /// <response code="200">Продукт найден</response>
        /// <response code="404">Продукт не найден</response>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Product))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Product>> GetById(int id)
        {
            _logger.LogInformation("Getting product with ID {ProductId}", id);
            
            var product = await _repository.GetByIdAsync(id);
            
            if (product == null)
            {
                _logger.LogWarning("Product with ID {ProductId} not found", id);
                return NotFound(new { message = $"Product with ID {id} not found" });
            }
            
            return Ok(product);
        }

        /// <summary>
        /// Создать новый продукт
        /// </summary>
        /// <param name="product">Данные нового продукта</param>
        /// <returns>Созданный продукт</returns>
        /// <response code="201">Продукт успешно создан</response>
        /// <response code="400">Некорректные данные (ошибка валидации)</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(Product))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Product>> Create([FromBody] Product product)
        {
            // [ApiController] автоматически проверяет ModelState
            // Но можно добавить дополнительную бизнес-логику
            if (product.Price <= 0)
            {
                ModelState.AddModelError(nameof(product.Price), "Price must be greater than zero");
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Creating new product: {ProductName}", product.Name);
            
            var created = await _repository.CreateAsync(product);
            
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>
        /// Обновить существующий продукт
        /// </summary>
        /// <param name="id">ID продукта</param>
        /// <param name="product">Обновлённые данные продукта</param>
        /// <returns>Без содержимого</returns>
        /// <response code="204">Продукт успешно обновлён</response>
        /// <response code="400">ID в URL не совпадает с ID в теле запроса</response>
        /// <response code="404">Продукт не найден</response>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] Product product)
        {
            if (id != product.Id)
            {
                return BadRequest(new { message = "ID in URL does not match ID in body" });
            }

            _logger.LogInformation("Updating product with ID {ProductId}", id);

            var updated = await _repository.UpdateAsync(product);
            
            if (!updated)
            {
                _logger.LogWarning("Product with ID {ProductId} not found for update", id);
                return NotFound();
            }
            
            return NoContent();
        }

        /// <summary>
        /// Удалить продукт
        /// </summary>
        /// <param name="id">ID продукта</param>
        /// <returns>Без содержимого</returns>
        /// <response code="204">Продукт успешно удалён</response>
        /// <response code="404">Продукт не найден</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            _logger.LogInformation("Deleting product with ID {ProductId}", id);

            var deleted = await _repository.DeleteAsync(id);
            
            if (!deleted)
            {
                _logger.LogWarning("Product with ID {ProductId} not found for deletion", id);
                return NotFound();
            }
            
            return NoContent();
        }
    }
}
