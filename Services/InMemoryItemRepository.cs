using System.Collections.Generic;
using task1.Models;

namespace task1.Services
{
    public class InMemoryItemRepository : IItemRepository
    {
        private readonly List<Item> _items = new();
        private int _nextId = 1;
        private readonly object _lock = new();

        public InMemoryItemRepository()
        {
            Add(new Item { Title = "Clean Code", Author = "Robert C. Martin", Year = 2008, Price = 45.5m });
            Add(new Item { Title = "The Pragmatic Programmer", Author = "Andrew Hunt", Year = 1999, Price = 50m });
        }

        public IReadOnlyList<Item> GetAll()
        {
            lock (_lock)
            {
                // возвращаем копию списка, чтобы внешний код не мог модифицировать внутренний список
                return _items.Select(i => Clone(i)).ToList();
            }
        }

        public Item? GetById(int id)
        {
            lock (_lock)
            {
                var it = _items.FirstOrDefault(x => x.Id == id);
                return it is null ? null : Clone(it);
            }
        }

        public Item Add(Item item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));

            lock (_lock)
            {
                var newItem = new Item
                {
                    Id = _nextId++,
                    Title = item.Title,
                    Author = item.Author,
                    Year = item.Year,
                    Price = item.Price,
                    CreatedAt = DateTime.UtcNow
                };

                _items.Add(newItem);

                // возвращаем копию
                return Clone(newItem);
            }
        }

        private static Item Clone(Item src) =>
            new Item
            {
                Id = src.Id,
                Title = src.Title,
                Author = src.Author,
                Year = src.Year,
                Price = src.Price,
                CreatedAt = src.CreatedAt
            };
    }
}