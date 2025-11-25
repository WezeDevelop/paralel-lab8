using System;
using System.IO;
using System.Threading;

class Program
{
    static object locker = new object();
    static Random rnd = new Random();

    static int m = 5; // кількість рядків і кількість потоків
    static int n = 8; // кількість стовпців

    static int[,] matrix = new int[m, n];

    static void Main()
    {
        // 1) Генерація матриці
        GenerateMatrix();

        // 2) Одноразовий вивід інформації (single)
        Console.WriteLine("Лабораторна робота №8");
        Console.WriteLine("Тема: Використання функцій блокування та синхронізації технології OpenMP");
        Console.WriteLine("Група: 302-ТК");
        Console.WriteLine("ПІБ: Кутейко Роман");
        Console.WriteLine("Варіант: 15");
        Console.WriteLine("Завдання: Порахувати кількість нулів у кожному рядку");

        // файл очищаємо перед запуском
        File.WriteAllText("output.txt", "");

        // 3) Створення та запуск потоків
        Thread[] threads = new Thread[m];

        for (int i = 0; i < m; i++)
        {
            int row = i;
            threads[i] = new Thread(() => ProcessRow(row));
            threads[i].Start();
        }

        // Очікуємо завершення
        foreach (var t in threads)
            t.Join();

        Console.WriteLine("\nГотово! Результати у файлі output.txt");
    }

    // Генерація матриці
    static void GenerateMatrix()
    {
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                matrix[i, j] = rnd.Next(-2, 3); // -2..2 (щоб були нулі)

        Console.WriteLine("Матриця A:");
        for (int i = 0; i < m; i++)
        {
            for (int j = 0; j < n; j++)
                Console.Write($"{matrix[i, j],3}");
            Console.WriteLine();
        }
        Console.WriteLine();
    }

    // Обробка рядка матриці потоком
    static void ProcessRow(int row)
    {
        // Підрахунок нулів у рядку
        int zeroCount = 0;
        for (int j = 0; j < n; j++)
            if (matrix[row, j] == 0)
                zeroCount++;

        bool entered = false;

        // 4) Спроба увійти в закриту секцію
        Log($"Потік {row}: Початок закритої секції...");

        // спроба увійти (не блокує)
        if (Monitor.TryEnter(locker))
        {
            try
            {
                entered = true;

                // запис результату
                File.AppendAllText("output.txt",
                    $"Потік {row}: Кількість нулів = {zeroCount}\n");
            }
            finally
            {
                Monitor.Exit(locker);
            }
        }
        else
        {
            // якщо потік НЕ увійшов
            File.AppendAllText("output.txt",
                $"Потік {row}: Не зміг увійти у критичну секцію\n");
        }

        // вихід із секції
        Log($"Потік {row}: Кінець закритої секції...");
    }

    static void Log(string message)
    {
        lock (locker)
        {
            File.AppendAllText("output.txt", message + "\n");
        }
    }
}
