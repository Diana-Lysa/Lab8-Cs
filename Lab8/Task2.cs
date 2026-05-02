using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

class Task2
{
    public static void RunTask2()
    {
        Console.OutputEncoding = Encoding.UTF8;

        string inputPath = "input2.txt"; 
        string outputPath = "output2.txt";

        try
        {
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "Тест діапазонів: a-d, k-t, x-z. Також спробуємо c-e.");
            }

            string text = File.ReadAllText(inputPath);

            string pattern = @"([a-z])-([a-z])";

            string result = Regex.Replace(text, pattern, m =>
            {
                char start = m.Groups[1].Value[0];
                char end = m.Groups[2].Value[0];

                if (start < end)
                {
                    StringBuilder sequence = new StringBuilder();
                    for (char c = start; c <= end; c++)
                    {
                        sequence.Append(c);
                    }
                    return sequence.ToString();
                }

                return m.Value; 
            });

            File.WriteAllText(outputPath, result);

            Console.WriteLine("Завдання 2 виконано!");
            Console.WriteLine($"Оригінал: {text}");
            Console.WriteLine($"Результат: {result}");
            Console.WriteLine($"Результат збережено у {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }
    }
}
