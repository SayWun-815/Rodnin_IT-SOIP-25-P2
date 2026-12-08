using System;
using System.Collections.Generic;

class Program
{
    static string ReadNonEmpty(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string s = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(s)) return s;
            Console.WriteLine("Значение не может быть пустым.");
        }
    }

    static void Main()
    {
        var book = new Dictionary<string, string>();
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("Телефонная книга");
            Console.WriteLine("1. Добавить контакт");
            Console.WriteLine("2. Удалить контакт");
            Console.WriteLine("3. Найти контакт по имени");
            Console.WriteLine("4. Изменить номер телефона");
            Console.WriteLine("5. Вывести все контакты");
            Console.WriteLine("0. Выйти из программы");
            Console.Write("Выбор: ");

            string choice = Console.ReadLine()?.Trim();

            switch (choice)
            {
                case "1":
                {
                    string name = ReadNonEmpty("Имя: ");
                    if (book.ContainsKey(name))
                    {
                        Console.WriteLine($"Контакт «{name}» уже существует.");
                        break;
                    }
                    string phone = ReadNonEmpty("Телефон: ");
                    book.Add(name, phone);
                    Console.WriteLine("Контакт добавлен.");
                    break;
                }
                case "2":
                {
                    string name = ReadNonEmpty("Имя для удаления: ");
                    if (book.Remove(name))
                        Console.WriteLine("Контакт удалён.");
                    else
                        Console.WriteLine($"Контакт «{name}» не найден.");
                    break;
                }
                case "3":
                {
                    string name = ReadNonEmpty("Имя для поиска: ");
                    if (book.TryGetValue(name, out string phone))
                        Console.WriteLine($"{name}: {phone}");
                    else
                        Console.WriteLine($"Контакт «{name}» не найден.");
                    break;
                }
                case "4":
                {
                    string name = ReadNonEmpty("Имя: ");
                    if (book.TryGetValue(name, out string oldPhone))
                    {
                        Console.WriteLine($"Текущий номер: {oldPhone}");
                        book[name] = ReadNonEmpty("Новый номер: ");
                        Console.WriteLine("Номер изменён.");
                    }
                    else
                    {
                        Console.WriteLine($"Контакт «{name}» не найден.");
                    }
                    break;
                }
                case "5":
                {
                    if (book.Count == 0)
                    {
                        Console.WriteLine("Телефонная книга пуста.");
                        break;
                    }
                    Console.WriteLine($"Контактов: {book.Count}");
                    foreach (var pair in book)
                        Console.WriteLine($"{pair.Key}: {pair.Value}");
                    break;
                }
                case "0":
                    running = false;
                    Console.WriteLine("До свидания!");
                    break;
                default:
                    Console.WriteLine("Неверный пункт меню.");
                    break;
            }
        }
    }
}
