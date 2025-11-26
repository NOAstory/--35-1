using System;
using System.Collections.Generic;

class Program
{
    private const string CommandExit = "exit";
    private const string CommandSum = "sum";

    static void Main(string[] args)
    {
        List<int> numbers = new List<int>();
        string input;
        bool isRunning = true;

        Console.WriteLine("Программа для записи и суммирования чисел");
        Console.WriteLine("Команды:");
        Console.WriteLine($"  {CommandSum} - вывести сумму всех введенных чисел");
        Console.WriteLine($"  {CommandExit} - выйти из программы");
        Console.WriteLine("  Введите число для добавления в список");

        while (isRunning)
        {
            Console.Write("Введите число или команду: ");
            input = Console.ReadLine();

            if (input.ToLower() == CommandExit)
            {
                isRunning = false;
                Console.WriteLine("Выход из программы...");
            }
            else if (input.ToLower() == CommandSum)
            {
                ProcessSumCommand(numbers);
            }
            else
            {
                ProcessNumberInput(input, numbers);
            }
        }
    }

    static void ProcessSumCommand(List<int> numbersList)
    {
        if (numbersList.Count == 0)
        {
            Console.WriteLine("Список чисел пуст. Сумма: 0");
        }
        else
        {
            int sum = CalculateSum(numbersList);
            Console.WriteLine($"Сумма всех введенных чисел: {sum}");
            Console.WriteLine($"Количество чисел в списке: {numbersList.Count}");
        }
    }

    static void ProcessNumberInput(string input, List<int> numbersList)
    {
        if (int.TryParse(input, out int number))
        {
            numbersList.Add(number);
            Console.WriteLine($"Число {number} добавлено в список.");
        }
        else
        {
            Console.WriteLine("Ошибка: введите корректное целое число или команду (sum/exit)!");
        }
    }

    static int CalculateSum(List<int> numbersList)
    {
        int sum = 0;
        foreach (int number in numbersList)
        {
            sum += number;
        }
        return sum;
    }
}