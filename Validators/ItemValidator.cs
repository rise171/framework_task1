using task1.Models;

namespace Task1Framework.Validators;

public static class ItemValidator
{
    public static (bool IsValid, string ErrorMessage) Validate(Item item)
    {
        if (string.IsNullOrWhiteSpace(item.Title))
        {
            return (false, "Название книги не может быть пустым");
        }

        if (item.Title.Length > 200)
        {
            return (false, "Название книги не может превышать 200 символов");
        }

        if (string.IsNullOrWhiteSpace(item.Author))
        {
            return (false, "Имя автора не может быть пустым");
        }

        if (item.Author.Length > 100)
        {
            return (false, "Имя автора не может превышать 100 символов");
        }

        if (item.Year < 1000 || item.Year > DateTime.Now.Year)
        {
            return (false, $"Год издания должен быть между 1000 и {DateTime.Now.Year}");
        }

        if (item.Price < 0)
        {
            return (false, "Цена не может быть отрицательной");
        }

        if (item.Price > 1_000_000)
        {
            return (false, "Цена не может превышать 1,000,000");
        }

        return (true, string.Empty);
    }
}