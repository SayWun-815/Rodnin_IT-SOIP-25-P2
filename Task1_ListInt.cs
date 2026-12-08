using System;
using System.Collections.Generic;
using System.Globalization;

class Program
{
    static void PrintList(List<int> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            Console.Write(list[i]);
            if (i < list.Count - 1) Console.Write(" ");
        }
        Console.WriteLine();
    }

    static void Main()
    {
        const int N = 10;
        var numbers = new List<int>();

        Console.WriteLine($"Введите {N} целых чисел:");
        while (numbers.Count < N)
        {
            Console.Write($"Число {numbers.Count + 1}: ");
            if (int.TryParse(Console.ReadLine(), out int value))
                numbers.Add(value);
            else
                Console.WriteLine("Ошибка: введите целое число.");
        }

        Console.Write("Исходный список: ");
        PrintList(numbers);

        int max = numbers[0];
        int min = numbers[0];
        long sum = 0;
        foreach (int n in numbers)
        {
            if (n > max) max = n;
            if (n < min) min = n;
            sum += n;
        }
        Console.WriteLine($"Максимум: {max}");
        Console.WriteLine($"Минимум: {min}");

        double average = (double)sum / numbers.Count;
        Console.WriteLine("Среднее значение: " + average.ToString("0.##", CultureInfo.InvariantCulture));

        numbers.RemoveAll(x => x % 2 == 0);

        numbers.Sort();

        Console.Write("Итоговый список: ");
        if (numbers.Count == 0)
            Console.WriteLine("(пусто — все числа были чётными)");
        else
            PrintList(numbers);
    }
}
