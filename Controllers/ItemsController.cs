using Microsoft.AspNetCore.Mvc;
using task1.Models;
using task1.Services;
using Task1Framework.Validators;

namespace Task1Framework.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ItemsController : ControllerBase
{
    private readonly ItemRepository _repository;
    private readonly ILogger<ItemsController> _logger;

    public ItemsController(ItemRepository repository, ILogger<ItemsController> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Item>>> GetItems(
        [FromQuery] string? sortBy = null,
        [FromQuery] string? author = null)
    {
        var items = await _repository.GetAllAsync();

        // Фильтрация по автору
        if (!string.IsNullOrWhiteSpace(author))
        {
            items = items.Where(i => i.Author.Contains(author, StringComparison.OrdinalIgnoreCase));
        }

        // Сортировка
        if (!string.IsNullOrWhiteSpace(sortBy))
        {
            items = sortBy.ToLower() switch
            {
                "title" => items.OrderBy(i => i.Title),
                "author" => items.OrderBy(i => i.Author),
                "year" => items.OrderBy(i => i.Year),
                "price" => items.OrderBy(i => i.Price),
                _ => items
            };
        }

        return Ok(items);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Item>> GetItem(int id)
    {
        var item = await _repository.GetByIdAsync(id);

        if (item == null)
        {
            throw new KeyNotFoundException($"Элемент с ID {id} не найден");
        }

        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<Item>> CreateItem(Item item)
    {
        // Валидация
        var (isValid, errorMessage) = ItemValidator.Validate(item);
        if (!isValid)
        {
            throw new ArgumentException(errorMessage);
        }

        var createdItem = await _repository.CreateAsync(item);

        _logger.LogInformation("Created new item with ID {ItemId}", createdItem.Id);

        return CreatedAtAction(nameof(GetItem), new { id = createdItem.Id }, createdItem);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateItem(int id, Item item)
    {
        if (id != item.Id)
        {
            return BadRequest("ID в URL не совпадает с ID элемента");
        }

        var (isValid, errorMessage) = ItemValidator.Validate(item);
        if (!isValid)
        {
            throw new ArgumentException(errorMessage);
        }

        var updated = await _repository.UpdateAsync(item);

        if (!updated)
        {
            throw new KeyNotFoundException($"Элемент с ID {id} не найден");
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteItem(int id)
    {
        var deleted = await _repository.DeleteAsync(id);

        if (!deleted)
        {
            throw new KeyNotFoundException($"Элемент с ID {id} не найден");
        }

        return NoContent();
    }
}