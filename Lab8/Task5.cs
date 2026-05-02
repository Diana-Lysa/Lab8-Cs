using System;
using System.IO;

class Task5
{
    public static void RunTask5()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        string lastName = "Lysa";
        string rootPath = @"D:\temp";
        string dir1 = Path.Combine(rootPath, lastName + "1");
        string dir2 = Path.Combine(rootPath, lastName + "2");

        try
        {
            if (!Directory.Exists(rootPath)) Directory.CreateDirectory(rootPath);
            Directory.CreateDirectory(dir1);
            Directory.CreateDirectory(dir2);
            Console.WriteLine("Папки створено.");

            string f1 = Path.Combine(dir1, "t1.txt");
            string f2 = Path.Combine(dir1, "t2.txt");

            File.WriteAllText(f1, "Шевченко Степан Іванович, 2001 року народження, місце проживання м. Суми");
            File.WriteAllText(f2, "Комар Сергій Федорович, 2000 року народження, місце проживання м. Київ");
            Console.WriteLine("Файли t1.txt та t2.txt створено.");

            string f3 = Path.Combine(dir2, "t3.txt");
            string content1 = File.ReadAllText(f1);
            string content2 = File.ReadAllText(f2);
            File.WriteAllText(f3, content1 + Environment.NewLine + content2);
            Console.WriteLine("Файл t3.txt створено (об'єднано дані).");

            PrintFileInfo(f1, f2, f3);

            string f2NewPath = Path.Combine(dir2, "t2.txt");
            if (File.Exists(f2NewPath)) File.Delete(f2NewPath); 
            File.Move(f2, f2NewPath);
            Console.WriteLine("Файл t2.txt перенесено.");

            string f1CopyPath = Path.Combine(dir2, "t1.txt");
            File.Copy(f1, f1CopyPath, true);
            Console.WriteLine("Файл t1.txt скопійовано.");

            string allDirPath = Path.Combine(rootPath, "ALL");
            if (Directory.Exists(allDirPath)) Directory.Delete(allDirPath, true);
            Directory.Move(dir2, allDirPath);

            Directory.Delete(dir1, true);
            Console.WriteLine("Папки перейменовано/вилучено.");

            Console.WriteLine("\n Повна інформація про файли папки ALL");
            string[] allFiles = Directory.GetFiles(allDirPath);
            foreach (string file in allFiles)
            {
                FileInfo fi = new FileInfo(file);
                Console.WriteLine($"Назва: {fi.Name}, Розмір: {fi.Length} байт, Створено: {fi.CreationTime}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }
    }

    static void PrintFileInfo(params string[] paths)
    {
        Console.WriteLine("\nІнформація про створені файли");
        foreach (string path in paths)
        {
            FileInfo fi = new FileInfo(path);
            Console.WriteLine($"Файл: {fi.Name}, Шлях: {fi.FullName}, Розмір: {fi.Length} байт");
        }
    }
}
