using task1.Models;

namespace task1.Services;

public class ItemRepository
{
    private readonly List<Item> _items = new();
    private int _currentId = 1;
    private readonly object _lock = new();

    public List<Item> GetAll() => _items;

    public Item? GetById(int id) =>
        _items.FirstOrDefault(x => x.Id == id);

    public Item Add(Item item)
    {
        lock (_lock)
        {
            item.Id = _currentId++;
            item.CreatedAt = DateTime.UtcNow;

            _items.Add(item);
        }

        return item;
    }
}