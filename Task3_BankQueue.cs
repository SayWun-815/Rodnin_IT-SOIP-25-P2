using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var queue = new Queue<string>();
        var history = new Stack<string>();
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("Обслуживание клиентов банка");
            Console.WriteLine("1. Добавить клиента в очередь");
            Console.WriteLine("2. Обслужить следующего клиента");
            Console.WriteLine("3. Показать текущую очередь");
            Console.WriteLine("4. Показать историю обслуживания");
            Console.WriteLine("5. Отменить последнее обслуживание");
            Console.WriteLine("6. Показать количество ожидающих клиентов");
            Console.WriteLine("0. Выйти из программы");
            Console.Write("Выбор: ");

            string choice = Console.ReadLine()?.Trim();

            switch (choice)
            {
                case "1":
                {
                    Console.Write("Имя клиента: ");
                    string name = Console.ReadLine()?.Trim();
                    if (string.IsNullOrEmpty(name))
                    {
                        Console.WriteLine("Имя не может быть пустым.");
                        break;
                    }
                    queue.Enqueue(name);
                    Console.WriteLine($"Клиент «{name}» добавлен в очередь. Позиция: {queue.Count}.");
                    break;
                }
                case "2":
                {
                    if (queue.Count == 0)
                    {
                        Console.WriteLine("Очередь пуста — обслуживать некого.");
                        break;
                    }
                    string client = queue.Dequeue();
                    history.Push(client);
                    Console.WriteLine($"Обслужен клиент: {client}.");
                    if (queue.Count > 0)
                        Console.WriteLine($"Следующий в очереди: {queue.Peek()}.");
                    break;
                }
                case "3":
                {
                    if (queue.Count == 0)
                    {
                        Console.WriteLine("Очередь пуста.");
                        break;
                    }
                    Console.WriteLine("Текущая очередь:");
                    int i = 1;
                    foreach (string c in queue)
                        Console.WriteLine($"{i++}. {c}");
                    break;
                }
                case "4":
                {
                    if (history.Count == 0)
                    {
                        Console.WriteLine("История обслуживания пуста.");
                        break;
                    }
                    Console.WriteLine("История (от последнего к первому):");
                    int i = 1;
                    foreach (string c in history)
                        Console.WriteLine($"{i++}. {c}");
                    break;
                }
                case "5":
                {
                    if (history.Count == 0)
                    {
                        Console.WriteLine("История пуста — отменять нечего.");
                        break;
                    }
                    string client = history.Pop();

                    var rebuilt = new Queue<string>();
                    rebuilt.Enqueue(client);
                    while (queue.Count > 0)
                        rebuilt.Enqueue(queue.Dequeue());
                    queue = rebuilt;

                    Console.WriteLine($"Обслуживание отменено. «{client}» возвращён в начало очереди.");
                    break;
                }
                case "6":
                    Console.WriteLine($"Ожидающих клиентов: {queue.Count}");
                    break;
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
