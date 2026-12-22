/*
Ответы:
1)Литерал — это фиксированное значение, записанное прямо в исходном коде программы.
   - double: 3.14 (или 5.0)
   - string: "Привет, мир"
   - char: 'A'
2)Отличие char от string и кавычки:
   - char хранит ровно один символ Unicode (значимый тип) и записывается в одинарных кавычках: 'a'.
   - string хранит последовательность символов (ссылочный тип) и записывается в двойных кавычках: "abc".
3)Ключевое слово var:
   - var включает неявную типизацию: компилятор сам определяет тип переменной на этапе компиляции по значению справа от знака =.
   - var x; не скомпилируется, потому что переменная не инициализирована и компилятор не знает, какой тип ей назначить.
   - var y = null; не скомпилируется, так как null не имеет конкретного типа (подходит для любого ссылочного типа).
   - После var n = 5; написать n = "text"; нельзя: переменная n уже получила строгий тип int, и C# не разрешит записать в неё строку.
4)Отличия int.Parse, Convert.ToInt32 и int.TryParse (при вводе "abc"):
   - int.Parse("abc") — принимает только строку; при вводе "abc" выбросит исключение FormatException (программа упадет).
   - Convert.ToInt32("abc") — умеет работать с разными типами (и при передаче null вернёт 0), но на строке "abc" тоже выбросит FormatException.
   - int.TryParse("abc", out int res) — безопасный метод без исключений: при вводе "abc" он просто вернёт false, а в переменную res запишет 0.
5)Предсказание вывода кода:
   a) Выведет: A	B\C  и длину 5 (табуляция \t и экранированный слеш \\ считаются по 1 символу).
   b) Выведет: C:\temp\new  и длину 11 (символ @ отключает обработку escape-последовательностей).
   c) Выведет: 66  и  B (код символа 'A' в таблице ASCII/Unicode равен 65; 65 + 1 = 66, а приведение к (char) даёт следующую букву 'B').
   d) Выведет: 3, затем 3, затем 3.5 (при делении int на int дробная часть отбрасывается до записи в double; явное приведение (double)a делает деление дробным).
5.3) Console.WriteLine(nums[nums.Length]);
   - Выбросит ошибку времени выполнения IndexOutOfRangeException (индекс за пределами массива), так как индексация начинается с 0, и последний элемент имеет индекс nums.Length - 1.
5.4) int[] b = nums; b[0] = 100;
   - nums[0] станет равен 100. Массив — это ссылочный тип, поэтому в переменную b скопировалась только ссылка на тот же самый массив в памяти.
   - Два способа создать независимую копию:
     1) int[] copy1 = (int[])nums.Clone();
     2) int[] copy2 = new int[nums.Length]; Array.Copy(nums, copy2, nums.Length); (или nums.ToArray() из LINQ).
*/

using System;
static class MyMath
{
    public static int Square(int x)
    {
        return x * x;
    }
    public static int Max(int a, int b)
    {
        return a > b ? a : b;
    }
    public static bool IsEven(int n)
    {
        return n % 2 == 0;
    }
    public static void PrintLine(string text)
    {
        Console.WriteLine("-----");
        Console.WriteLine(text);
        Console.WriteLine("-----");
    }
}
class Lamp
{
    bool IsOn = false;
    public void TurnOn()
    {
        IsOn = true;
    }
    public void TurnOff()
    {
        IsOn = false;
    }
    public string Status()
    {
        return IsOn ? "Включена" : "Выключена";
    }
}
class Program
{
    static void Main()
    {
        Console.WriteLine(">>>Проверка примеров из задания 2");
        CheckCodeExamples();
        Console.WriteLine("\n>>> Задание 3: Escape-последовательности ");
        EscapeTask();
        Console.WriteLine("\n>>> Задание 4.1: Класс MyMath ");
        TestMyMath();
        Console.WriteLine("\n>>> Задание 4.2: Класс Lamp ");
        TestLamp();
        Console.WriteLine("\n>>> Задание 5.1 и 5.2: Массивы ");
        ArraysTask();
        Console.WriteLine("\n>>>Задание 5.4: Ссылки на массив ");
        ArrayReferenceTask();
    }
    static void CheckCodeExamples()
    {
        string s = "A\tB\\C";
        Console.WriteLine(s);
        Console.WriteLine(s.Length);
        string p = @"C:\temp\new";
        Console.WriteLine(p);
        Console.WriteLine(p.Length);
        char c = 'A';
        Console.WriteLine(c + 1);
        Console.WriteLine((char)(c + 1));
        int a = 7;
        int b = 2;
        Console.WriteLine(a / b);
        double d = a / b;
        Console.WriteLine(d);
        Console.WriteLine((double)a / b);
    }
    static void EscapeTask()
    {
        Console.WriteLine("Имя:\tОлег\nПуть: \"C:\\Users\\Admin\"\n\u00A9 2026");
    }
    static void TestMyMath()
    {
        Console.WriteLine($"Square(5) = {MyMath.Square(5)}");
        Console.WriteLine($"Max(12, 8) = {MyMath.Max(12, 8)}");
        Console.WriteLine($"IsEven(4) = {MyMath.IsEven(4)}");
        MyMath.PrintLine("Тестовый текст");
    }
    static void TestLamp()
    {
        Lamp lamp = new Lamp();
        Console.WriteLine($"Статус при создании: {lamp.Status()}");
        lamp.TurnOn();
        Console.WriteLine($"После TurnOn(): {lamp.Status()}");
        lamp.TurnOff();
        Console.WriteLine($"После TurnOff(): {lamp.Status()}");
    }
    static void ArraysTask()
    {
        int[] nums = { 5, 3, 9, 1, 7 };
        Console.WriteLine($"Длина массива: {nums.Length}");
        Console.WriteLine($"Первый элемент: {nums[0]}");
        Console.WriteLine($"Последний элемент (через GetValue): {nums.GetValue(nums.Length - 1)}");
        int sum = 0;
        int min = nums[0];
        int max = nums[0];
        for (int i = 0; i < nums.Length; i++)
        {
            sum += nums[i];
            if (nums[i] < min) min = nums[i];
            if (nums[i] > max) max = nums[i];
        }
        Console.WriteLine($"Сумма: {sum}, Мин: {min}, Макс: {max}");

        Array.Sort(nums);
        Console.WriteLine("После Sort: " + string.Join(", ", nums));

        Array.Reverse(nums);
        Console.WriteLine("После Reverse: " + string.Join(", ", nums));
        int index9 = Array.IndexOf(nums, 9);
        Console.WriteLine($"Индекс числа 9: {index9}");

        int[] copyDst = new int[3];
        Array.Copy(nums, copyDst, 3);
        Console.WriteLine("Скопированные 3 элемента (Copy): " + string.Join(", ", copyDst));

        Array.Resize(ref nums, 8);
        Console.WriteLine("После Resize до 8: " + string.Join(", ", nums));
        Array.Clear(nums, 0, 2);
        Console.WriteLine("После Clear(0, 2): " + string.Join(", ", nums));
    }
    static void ArrayReferenceTask()
    {
        int[] nums = { 5, 3, 9, 1, 7 };
        int[] b = nums;
        b[0] = 100;
        Console.WriteLine($"nums[0] после изменения b[0] = 100: {nums[0]}");
    }
}
