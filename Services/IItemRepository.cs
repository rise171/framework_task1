using System.Collections.Generic;
using task1.Models;

namespace task1.Services
{
    public interface IItemRepository
    {
        IReadOnlyList<Item> GetAll();
        Item? GetById(int id);
        Item Add(Item item);
    }
}