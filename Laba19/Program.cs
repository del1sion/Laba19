using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите трехзначное число: ");
        int k = int.Parse(Console.ReadLine());

        char C2 = (char)('0' + k / 100);       // левая цифра
        char C1 = (char)('0' + (k / 10) % 10); // средняя
        char C0 = (char)('0' + k % 10);        // правая

        Console.WriteLine("Левая цифра: " + C2);
        Console.WriteLine("Средняя цифра: " + C1);
        Console.WriteLine("Правая цифра: " + C0);
    }
}