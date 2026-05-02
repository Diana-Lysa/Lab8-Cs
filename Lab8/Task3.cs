using System;
using System.IO;
using System.Text.RegularExpressions;

class Task3
{
    public static void RunTask3()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        string inputPath = "input3.txt";
        string outputPath = "output3.txt";

        try
        {
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "Привіт, світ! Світ чудовий, але цей світ потребує змін.");
            }

            string text = File.ReadAllText(inputPath);

            Console.WriteLine("Введіть слово, яке треба замінити:");
            string wordToFind = Console.ReadLine();

            Console.WriteLine("Введіть слово, на яке треба замінити:");
            string wordToReplace = Console.ReadLine();

            if (string.IsNullOrEmpty(wordToFind))
            {
                Console.WriteLine("Слово для пошуку не може бути порожнім.");
                return;
            }

            string pattern = @"\b" + Regex.Escape(wordToFind) + @"\b";

            string result = Regex.Replace(text, pattern, wordToReplace);

            File.WriteAllText(outputPath, result);

            Console.WriteLine("\nЗаміна завершена!");
            Console.WriteLine($"Результат збережено у {outputPath}");
            Console.WriteLine("Оновлений текст:");
            Console.WriteLine(result);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }
    }
}