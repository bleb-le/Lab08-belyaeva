// PrintLine();
// Console.WriteLine("Отчёт");
// PrintLine();
//
// PrintHeader("Первый заголовок");
// PrintHeader("Второй заголовок");
//
// Console.WriteLine(Max(3, 5));
// Console.WriteLine(Max(12, 7));
//
// Console.WriteLine(IsEven(4));
// Console.WriteLine(IsEven(7));
// Console.WriteLine(IsEven(0));
//
// int[] arr = { 120, 45, 300, 80, 15, 210 };
// Console.WriteLine(Average(arr));
// Console.WriteLine(CountGreater(arr, 100));
//
// double c1 = 0;
// Console.WriteLine($"{c1} °C = {ToFahrenheit(c1)} °F");
//
// double c2 = 100;
// Console.WriteLine($"{c2} °C = {ToFahrenheit(c2)} °F");
//
// double c3 = 37;
// Console.WriteLine($"{c3} °C = {ToFahrenheit(c3)} °F");
//
// Console.WriteLine(Factorial(5));
// for (int i = 2; i <= 50; i++)
// {
//     if (IsPrime(i))
//     {
//         Console.WriteLine(i);
//     }
// }
//
// int a6 = ReadPositive("Введите первое положительное число: ");
// int b6 = ReadPositive("Введите второе положительное число: ");
// Console.WriteLine($"Сумма: {Sum(a6, b6)}");

int choice;
do
{
    Console.WriteLine("1 - сумма двух чисел");
    Console.WriteLine("2 - большее из двух чисел");
    Console.WriteLine("3 - факториал");
    Console.WriteLine("0 - выход");
    Console.Write("Выберите пункт: ");
    choice = Convert.ToInt32(Console.ReadLine());

    switch (choice)
    {
        case 1:
            int x1 = Convert.ToInt32(Console.ReadLine());
            int y1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(Sum(x1, y1));
            break;
        case 2:
            int x2 = Convert.ToInt32(Console.ReadLine());
            int y2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(Max(x2, y2));
            break;
        case 3:
            int n3 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(Factorial(n3));
            break;
        case 0:
            break;
        default:
            Console.WriteLine("Нет такого пункта");
            break;
    }
} while (choice != 0);
static void PrintLine()
{
    Console.WriteLine("^_^");
}
static void PrintHeader(string title)
{
    PrintLine();
    Console.WriteLine(title);
    PrintLine();
}
static int Max(int a, int b)
{
    if (a > b)
    {
        return a;
    }
    return b;
}
static bool IsEven(int n)
{
    return n % 2 == 0;
}
static double Average(int[] arr)
{
    int sum = 0;
    foreach (int x in arr)
    {
        sum += x;
    }
    return (double)sum / arr.Length;
}
static int CountGreater(int[] arr, int limit)
{
    int count = 0;
    foreach (int x in arr)
    {
        if (x > limit)
        {
            count++;
        }
    }
    return count;
}
static double ToFahrenheit(double celsius)
{
    return celsius * 9 / 5 + 32;
}
static long Factorial(int n)
{
    long result = 1;
    for (int i = 2; i <= n; i++)
    {
        result *= i;
    }
    return result;
}
static bool IsPrime(int n)
{
    if (n < 2)
    {
        return false;
    }
    for (int i = 2; i * i <= n; i++)
    {
        if (n % i == 0)
        {
            return false;
        }
    }
    return true;
}
static int ReadPositive(string message)
{
    int value;
    do
    {
        Console.Write(message);
        value = Convert.ToInt32(Console.ReadLine());
    } while (value <= 0);
    return value;
}
static int Sum(int a, int b)
{
    return a + b;
}