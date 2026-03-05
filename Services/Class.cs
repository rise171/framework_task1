using System.Collections.Concurrent;
using task1.Models;
using task1.Services;

public class InMemoryItemRepository : ItemRepository
{
    private readonly ConcurrentDictionary<int, Item> _items = new();
    private int _nextId = 1;
    private readonly object _lock = new();

    public InMemoryItemRepository()
    {
        // Добавим несколько тестовых элементов
        SeedData();
    }

    public Task<IEnumerable<Item>> GetAllAsync()
    {
        return Task.FromResult(_items.Values.AsEnumerable());
    }

    public Task<Item?> GetByIdAsync(int id)
    {
        _items.TryGetValue(id, out var item);
        return Task.FromResult(item);
    }

    public Task<Item> CreateAsync(Item item)
    {
        lock (_lock)
        {
            item.Id = _nextId++;
            item.CreatedAt = DateTime.UtcNow;

            if (!_items.TryAdd(item.Id, item))
            {
                throw new InvalidOperationException("Failed to create item");
            }

            return Task.FromResult(item);
        }
    }

    public Task<bool> UpdateAsync(Item item)
    {
        if (!_items.ContainsKey(item.Id))
        {
            return Task.FromResult(false);
        }

        _items[item.Id] = item;
        return Task.FromResult(true);
    }

    public Task<bool> DeleteAsync(int id)
    {
        return Task.FromResult(_items.TryRemove(id, out _));
    }

    private void SeedData()
    {
        var books = new[]
        {
            new Item { Title = "Война и мир", Author = "Лев Толстой", Year = 1869, Price = 1200 },
            new Item { Title = "Преступление и наказание", Author = "Федор Достоевский", Year = 1866, Price = 950 },
            new Item { Title = "Мастер и Маргарита", Author = "Михаил Булгаков", Year = 1967, Price = 1100 },
        };

        foreach (var book in books)
        {
            book.Id = _nextId++;
            book.CreatedAt = DateTime.UtcNow;
            _items.TryAdd(book.Id, book);
        }
    }
}