using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Добро пожаловать!");
        Console.Write("Пожалуйста, введите ваше имя: ");

        string name = Console.ReadLine();

        Console.WriteLine($"Привет, {name}! Рад тебя видеть!");
        Console.WriteLine("Нажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}