using System;
enum HttpStatus : short
{
    Ok = 200,
    BadRequest = 400,
    Unauthorized = 401,
    Forbidden = 403,
    NotFound = 404
}
[Flags]
enum Roles
{
    None = 0,
    User = 1 << 0, // 1 (001)
    Moderator = 1 << 1, // 2 (010)
    Admin = 1 << 2 // 4 (100)
}
class Program
{
    static void Main()
    {
        Console.WriteLine(">>> Часть 1: Обычный enum <<<");
        Part1_RegularEnum();

        Console.WriteLine("\n>>> Часть 2: Флаговый enum <<<");
        Part2_FlagsEnum();

        Console.WriteLine("\n>>> Часть 3: Методы Enum <<<");
        Part3_EnumMethods();

        Console.WriteLine("\n>>> Часть 4: Мини-сценарий <<<");
        Part4_Scenario();
    }
    static void Part1_RegularEnum()
    {
        Console.WriteLine(HttpStatus.NotFound.ToString());
        HttpStatus status = (HttpStatus)401;
        Console.WriteLine(status);
    }
    static void Part2_FlagsEnum()
    {
        Roles userRoles = Roles.User | Roles.Moderator;
        Console.WriteLine(userRoles.ToString());
        Console.WriteLine($"Есть Admin: {userRoles.HasFlag(Roles.Admin)}");
        Console.WriteLine($"Есть Moderator: {userRoles.HasFlag(Roles.Moderator)}");
    }
    static void Part3_EnumMethods()
    {
        if (Enum.TryParse<Roles>("Admin", out Roles parsedAdmin))
        {
            Console.WriteLine($"Успешно распознано: {parsedAdmin}");
        }
        bool isSuperAdminParsed = Enum.TryParse<Roles>("SuperAdmin", out Roles parsedSuperAdmin);
        Console.WriteLine($"Результат TryParse для SuperAdmin: {isSuperAdminParsed}, значение: {parsedSuperAdmin}");
        /*
        Ответ на вопрос про TryParse("SuperAdmin"):
        Метод вернёт false (исключение не выбрасывается), а в выходную переменную запишется значение по умолчанию для enum — 0 (то есть Roles.None).
        */

        Console.WriteLine("Все значения HttpStatus:");
        foreach (HttpStatus code in Enum.GetValues<HttpStatus>())
        {
            Console.WriteLine($"{code} = {(short)code}");
        }
        HttpStatus unknownStatus = (HttpStatus)999;
        bool exists = Enum.IsDefined(typeof(HttpStatus), unknownStatus);
        Console.WriteLine($"IsDefined для 999: {exists}");
        /*
        Ответ на вопрос про IsDefined(999):
        Вернёт false. В C# любое целое число базового типа (short) можно явно привести к enum, даже если такой константы нет в объявлении.
        Метод IsDefined проверяет, действительно ли число 999 сопоставлено с каким-либо именованным членом в HttpStatus. Так как 999 там нет, результат — false.
        */
    }
    static void Part4_Scenario()
    {
        Roles myRole = Roles.User | Roles.Moderator;

        if (myRole == Roles.Admin)
            Console.WriteLine("Admin message");
        else
            Console.WriteLine("User message");
        /*
        Развёрнутый ответ на вопрос про '==' vs 'HasFlag':
        При myRole = Roles.User | Roles.Moderator (числовое значение 1 | 2 = 3, в двоичном виде 011):
        1. Сравнение (myRole == Roles.Admin) проверяет ПОЛНОЕ ТОЧНОЕ СОВПАДЕНИЕ всех битов (3 == 4 -> false). Даже если бы у пользователя были права Admin И User одновременно (4 | 1 = 5), оператор '==' всё равно вернул бы false, потому что набор ролей не равен строго одной роли Admin.
        2. Метод myRole.HasFlag(Roles.Admin) выполняет ПОБИТОВОЕ И: (myRole & Roles.Admin) == Roles.Admin (011 & 100 = 000 != 100 -> false). Он проверяет наличие конкретного флага внутри комбинации, независимо от других ролей. Здесь он вернул false именно потому, что бит Admin (4) не установлен в переменной myRole.
        */

        if (myRole.HasFlag(Roles.Admin))
            Console.WriteLine("Admin message");
        else if (myRole.HasFlag(Roles.Moderator))
            Console.WriteLine("Moderator & User message");
        else
            Console.WriteLine("User message");
    }
}

