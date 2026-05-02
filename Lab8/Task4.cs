using System;
using System.IO;

class Task4
{
    public static void RunTask4()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        string binFilePath = "numbers.dat";

        try
        {
            Console.WriteLine("Скільки чисел ви хочете записати у файл?");
            if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
            {
                Console.WriteLine("Некоректна кількість чисел.");
                return;
            }

            double[] numbers = new double[n];
            Console.WriteLine($"Введіть {n} дійсних чисел:");
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Число [{i + 1}]: ");
                double.TryParse(Console.ReadLine(), out numbers[i]);
            }

            using (BinaryWriter writer = new BinaryWriter(File.Open(binFilePath, FileMode.Create)))
            {
                foreach (double num in numbers)
                {
                    writer.Write(num);
                }
            }
            Console.WriteLine($"\nУсі числа успішно записані у файл: {binFilePath}");

            Console.WriteLine("\nПозитивні компоненти файлу:");
            bool foundPositive = false;

            using (BinaryReader reader = new BinaryReader(File.Open(binFilePath, FileMode.Open)))
            {
                while (reader.BaseStream.Position < reader.BaseStream.Length)
                {
                    double currentNum = reader.ReadDouble();
                    if (currentNum > 0)
                    {
                        Console.WriteLine(currentNum);
                        foundPositive = true;
                    }
                }
            }

            if (!foundPositive)
            {
                Console.WriteLine("Позитивних чисел у файлі не знайдено.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Сталася помилка: {ex.Message}");
        }
    }
}