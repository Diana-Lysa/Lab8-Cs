using System;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Яке завдання запустити? (1 або 2 або 3 або 4 або 5 ):");
        string choice = Console.ReadLine();

        if (choice == "1")
        {
            Task1.RunTask1();
        }
        else if (choice == "2")
        {
            Task2.RunTask2();
        }
        else if (choice == "3")
        {
            Task3.RunTask3();
        }
        else if (choice == "4")
        {
            Task4.RunTask4();
        }
        else if (choice == "5")
        {
            Task5.RunTask5();
        }
        else
        {
            Console.WriteLine("Невірний вибір.");
        }
    }
}