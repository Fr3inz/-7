
using System;

class Program
{
    static void Main()
    {
        // 1. Анкета с прогнозом возраста

        Console.WriteLine("Задание 1. Анкета");

        Console.Write("Введите имя: ");
        string name = Console.ReadLine();

        Console.Write("Введите фамилию: ");
        string surname = Console.ReadLine();

        Console.Write("Введите возраст: ");
        int age = int.Parse(Console.ReadLine());

        Console.Write("Введите город: ");
        string city = Console.ReadLine();

        Console.WriteLine("\nАнкета пользователя:");
        Console.WriteLine($"Имя: {name}");
        Console.WriteLine($"Фамилия: {surname}");
        Console.WriteLine($"Возраст: {age}");
        Console.WriteLine($"Город: {city}");

        Console.WriteLine($"\nЧерез 5 лет вам будет: {age + 5} лет");


        // 2. Калькулятор суммы чисел

        Console.WriteLine("\n-------------------------");
        Console.WriteLine("Задание 2. Калькулятор суммы");

        Console.Write("Введите первое число: ");
        int num1 = int.Parse(Console.ReadLine());

        Console.Write("Введите второе число: ");
        int num2 = int.Parse(Console.ReadLine());

        int sum = num1 + num2;

        Console.WriteLine($"Сумма чисел: {sum}");


        // 4. Конвертер валют

        Console.WriteLine("\n-------------------------");
        Console.WriteLine("Задание 4. Конвертер валют");

        Console.Write("Введите сумму в рублях: ");
        double rub = double.Parse(Console.ReadLine());

        double dollars = rub / 100;

        Console.WriteLine($"Это {dollars} USD");


        // 6. Перестановка местами

        Console.WriteLine("\n-------------------------");
        Console.WriteLine("Задание 6. Перестановка местами");

        Console.Write("Введите первое слово: ");
        string word1 = Console.ReadLine();

        Console.Write("Введите второе слово: ");
        string word2 = Console.ReadLine();

        Console.WriteLine($"Результат: {word2} {word1}");


        Console.WriteLine("\nПрограмма завершена!");
    }
}
