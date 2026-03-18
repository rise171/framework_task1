using Microsoft.AspNetCore.Mvc;
using task1.Models;
using task1.Services;
using task1.Validators;

namespace task1.Controllers;

[ApiController]
[Route("api/items")]
public class ItemsController : ControllerBase
{
    private readonly IItemRepository _repo;

    public ItemsController(IItemRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public IActionResult GetAll([FromQuery] string? author, [FromQuery] string? title, [FromQuery] string? sort)
    {
        var items = _repo.GetAll();

        // Фильтрация
        if (!string.IsNullOrWhiteSpace(author))
            items = items.Where(i => i.Author.Contains(author, StringComparison.OrdinalIgnoreCase)).ToList();

        if (!string.IsNullOrWhiteSpace(title))
            items = items.Where(i => i.Title.Contains(title, StringComparison.OrdinalIgnoreCase)).ToList();

        // Сортировка
        items = sort?.ToLower() switch
        {
            "price_asc" => items.OrderBy(i => i.Price).ToList(),
            "price_desc" => items.OrderByDescending(i => i.Price).ToList(),
            "year_asc" => items.OrderBy(i => i.Year).ToList(),
            "year_desc" => items.OrderByDescending(i => i.Year).ToList(),
            _ => items
        };

        return Ok(items);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var item = _repo.GetById(id);

        if (item == null)
            throw new Exception("Item not found");

        return Ok(item);
    }

    [HttpPost]
    [RequestSizeLimit(1024 * 1024)] // максимум 1 МБ
    public IActionResult Create(Item item)
    {
        var (isValid, errorMessage) = ItemValidator.Validate(item);
        if (!isValid)
            return BadRequest(new { error = errorMessage });

        var created = _repo.Add(item);
        return Ok(created);
    }
}
