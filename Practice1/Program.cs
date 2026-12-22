using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Задача 2: Температуры ===");
        Task2_Temperatures();

        Console.WriteLine("\n=== Задача 3: FizzBuzz ===");
        Task3_FizzBuzz();

        Console.WriteLine("\n=== Задача 4: Проверка пароля ===");
        Task4_PasswordCheck();

        Console.WriteLine("\n=== Задача 5: Массив и статистика ===");
        Task5_ArrayStats();

        Console.WriteLine("\n=== Задача 6*: Банкомат ===");
        Task6_Atm();
    }

    static void Task2_Temperatures()
    {
        int[] temps = { -5, 0, 12, 26, 18, -1, 31 };

        foreach (int t in temps)
        {
            string advice;
            if (t < 0)
                advice = "Холодно, наденьте пуховик";
            else if (t <= 15)
                advice = "Прохладно, нужна куртка";
            else if (t <= 25)
                advice = "Тепло, хватит кофты";
            else
                advice = "Жарко, берите футболку";

            Console.WriteLine($"{t}°C — {advice}");
        }
    }

    static void Task3_FizzBuzz()
    {
        for (int i = 1; i <= 30; i++)
        {
            if (i % 3 == 0 && i % 5 == 0)
                Console.WriteLine("FizzBuzz");
            else if (i % 3 == 0)
                Console.WriteLine("Fizz");
            else if (i % 5 == 0)
                Console.WriteLine("Buzz");
            else
                Console.WriteLine(i);
        }
    }

    static void Task4_PasswordCheck()
    {
        string secret = "csharp123";
        int attempts = 0;
        const int maxAttempts = 3;
        bool isAccessGranted = false;

        do
        {
            Console.Write($"Введите пароль (попытка {attempts + 1} из {maxAttempts}): ");
            string? input = Console.ReadLine();
            attempts++;

            if (input == secret)
            {
                Console.WriteLine("Доступ разрешён");
                isAccessGranted = true;
                break;
            }
            else
            {
                Console.WriteLine("Неверный пароль.");
            }
        } while (attempts < maxAttempts);

        if (!isAccessGranted)
        {
            Console.WriteLine("Аккаунт заблокирован");
        }
    }

    static void Task5_ArrayStats()
    {
        int[] numbers = { 14, 7, 22, 3, 45, 18, 9, 30 };

        int max = numbers[0];
        int evenSum = 0;
        int rangeCount = 0;

        for (int i = 0; i < numbers.Length; i++)
        {
            int current = numbers[i];

            if (current > max)
                max = current;

            if (current % 2 == 0)
                evenSum += current;

            if (current > 10 && current < 25)
                rangeCount++;
        }

        Console.WriteLine($"Максимум: {max}");
        Console.WriteLine($"Сумма чётных: {evenSum}");
        Console.WriteLine($"Чисел больше 10 и меньше 25: {rangeCount}");
    }

    static void Task6_Atm()
    {
        int balance = 1000;

        while (true)
        {
            Console.WriteLine("\nМеню банкомата:");
            Console.WriteLine("1 — Показать баланс");
            Console.WriteLine("2 — Пополнить счёт");
            Console.WriteLine("3 — Снять наличные");
            Console.WriteLine("4 — Выход из программы");
            Console.Write("Выберите действие: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.WriteLine($"Текущий баланс: {balance} руб.");
                    break;

                case "2":
                    Console.Write("Введите сумму для пополнения: ");
                    if (int.TryParse(Console.ReadLine(), out int deposit) && deposit > 0)
                    {
                        balance += deposit;
                        Console.WriteLine($"Счёт пополнен. Новый баланс: {balance} руб.");
                    }
                    else
                    {
                        Console.WriteLine("Ошибка: введите положительное число.");
                    }
                    break;

                case "3":
                    Console.Write("Введите сумму для снятия: ");
                    if (int.TryParse(Console.ReadLine(), out int withdraw) && withdraw > 0)
                    {
                        if (withdraw <= balance)
                        {
                            balance -= withdraw;
                            Console.WriteLine($"Выдано {withdraw} руб. Остаток: {balance} руб.");
                        }
                        else
                        {
                            Console.WriteLine("Недостаточно средств");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Ошибка: введите корректную сумму.");
                    }
                    break;

                case "4":
                    Console.WriteLine("Выход из банкомата...");
                    return;

                default:
                    Console.WriteLine("Неизвестная команда, выберите от 1 до 4.");
                    break;
            }
        }
    }
}

