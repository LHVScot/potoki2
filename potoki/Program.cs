using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Выберите задание (1-4):");
        Console.WriteLine("1. Поток выводит числа от 0 до 50");
        Console.WriteLine("2. Поток выводит числа в заданном диапазоне");
        Console.WriteLine("3. Несколько потоков выводят числа в диапазоне");
        Console.WriteLine("4. Поиск максимума, минимума и среднего в массиве");

        int choice;
        while (!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > 4)
        {
            Console.WriteLine("Введите число от 1 до 4:");
        }

        switch (choice)
        {
            case 1:
                Task1();
                break;
            case 2:
                Task2();
                break;
            case 3:
                Task3();
                break;
            case 4:
                Task4();
                break;
        }

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }

    // Задание 1: Поток выводит числа от 0 до 50
    static void Task1()
    {
        Console.WriteLine("\n=== Задание 1 ===");
        Thread thread = new Thread(() =>
        {
            for (int i = 0; i <= 50; i++)
            {
                Console.WriteLine($"Поток: {i}");
                Thread.Sleep(50); // Небольшая задержка для наглядности
            }
        });

        thread.Start();
        thread.Join(); // Ждем завершения потока
    }

    // Задание 2: Поток выводит числа в заданном диапазоне
    static void Task2()
    {
        Console.WriteLine("\n=== Задание 2 ===");

        Console.Write("Введите начало диапазона: ");
        int start = int.Parse(Console.ReadLine());

        Console.Write("Введите конец диапазона: ");
        int end = int.Parse(Console.ReadLine());

        Thread thread = new Thread(() =>
        {
            for (int i = start; i <= end; i++)
            {
                Console.WriteLine($"Поток: {i}");
                Thread.Sleep(50);
            }
        });

        thread.Start();
        thread.Join();
    }

    // Задание 3: Несколько потоков выводят числа в диапазоне
    static void Task3()
    {
        Console.WriteLine("\n=== Задание 3 ===");

        Console.Write("Введите количество потоков: ");
        int threadCount = int.Parse(Console.ReadLine());

        Console.Write("Введите начало диапазона: ");
        int start = int.Parse(Console.ReadLine());

        Console.Write("Введите конец диапазона: ");
        int end = int.Parse(Console.ReadLine());

        int totalNumbers = end - start + 1;
        int numbersPerThread = totalNumbers / threadCount;
        int remainder = totalNumbers % threadCount;

        Thread[] threads = new Thread[threadCount];

        for (int i = 0; i < threadCount; i++)
        {
            int threadIndex = i; // Для захвата в замыкание
            int threadStart = start + i * numbersPerThread;
            int threadEnd = threadStart + numbersPerThread - 1;

            // Последний поток получает остаток
            if (i == threadCount - 1)
            {
                threadEnd += remainder;
            }

            threads[i] = new Thread(() =>
            {
                for (int j = threadStart; j <= threadEnd; j++)
                {
                    Console.WriteLine($"Поток {threadIndex + 1}: {j}");
                    Thread.Sleep(50);
                }
            });
        }

        // Запускаем все потоки
        foreach (var thread in threads)
        {
            thread.Start();
        }

        // Ждем завершения всех потоков
        foreach (var thread in threads)
        {
            thread.Join();
        }
    }

    // Задание 4: Поиск максимума, минимума и среднего в массиве
    static void Task4()
    {
        Console.WriteLine("\n=== Задание 4 ===");

        // Генерируем массив из 10000 случайных чисел
        Random rand = new Random();
        int[] numbers = new int[10000];
        for (int i = 0; i < numbers.Length; i++)
        {
            numbers[i] = rand.Next(-10000, 10001);
        }

        Console.WriteLine($"Сгенерировано {numbers.Length} чисел");

        // Переменные для результатов
        int max = int.MinValue;
        int min = int.MaxValue;
        double average = 0;

        // Создаем потоки
        Thread maxThread = new Thread(() =>
        {
            max = numbers.Max();
            Console.WriteLine($"Поток поиска максимума завершен: {max}");
        });

        Thread minThread = new Thread(() =>
        {
            min = numbers.Min();
            Console.WriteLine($"Поток поиска минимума завершен: {min}");
        });

        Thread avgThread = new Thread(() =>
        {
            average = numbers.Average();
            Console.WriteLine($"Поток вычисления среднего завершен: {average:F2}");
        });

        // Запускаем потоки
        maxThread.Start();
        minThread.Start();
        avgThread.Start();

        // Ждем завершения всех потоков
        maxThread.Join();
        minThread.Join();
        avgThread.Join();

        // Выводим итоговые результаты
        Console.WriteLine("\n=== Итоговые результаты ===");
        Console.WriteLine($"Максимальное значение: {max}");
        Console.WriteLine($"Минимальное значение: {min}");
        Console.WriteLine($"Среднее значение: {average:F2}");

        // Проверка с помощью LINQ (для сравнения)
        Console.WriteLine("\n=== Проверка (с использованием LINQ) ===");
        Console.WriteLine($"Максимум (LINQ): {numbers.Max()}");
        Console.WriteLine($"Минимум (LINQ): {numbers.Min()}");
        Console.WriteLine($"Среднее (LINQ): {numbers.Average():F2}");
    }
}