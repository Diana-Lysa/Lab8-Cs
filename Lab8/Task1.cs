using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Linq;

class Task1
{
    public static void RunTask1()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        string inputPath = "input.txt";
        string outputPath = "output.txt";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.WriteLine("Помилка: Файл input.txt не знайдено!");
                return;
            }

            string text = File.ReadAllText(inputPath);

            string pattern = @"\b(?:[01]\d|2[0-4]):(?:[0-5]\d|60):(?:[0-5]\d|60)\b";

            MatchCollection matches = Regex.Matches(text, pattern);

            using (StreamWriter sw = new StreamWriter(outputPath))
            {
                sw.WriteLine("Знайдені часові мітки:");
                foreach (Match match in matches)
                {
                    sw.WriteLine(match.Value);
                }
            }

            Console.WriteLine($"Кількість знайдених часових міток: {matches.Count}");
            Console.WriteLine("\nВведіть значення часу, яке хочете замінити:");
            string oldValue = Console.ReadLine();
            Console.WriteLine("Введіть нове значення:");
            string newValue = Console.ReadLine();

            string updatedText = text;
            if (!string.IsNullOrEmpty(oldValue))
            {
                updatedText = updatedText.Replace(oldValue, newValue);
            }

            Console.WriteLine("Яке значення часу вилучити? (натисніть Enter, щоб пропустити):");
            string toRemove = Console.ReadLine();

            if (!string.IsNullOrEmpty(toRemove))
            {
                updatedText = updatedText.Replace(toRemove, "");
            }

            File.WriteAllText("updated_text.txt", updatedText);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Сталася помилка: {ex.Message}");
        }
    }
}
