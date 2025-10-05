// See https://aka.ms/new-console-template for more information
using System.Globalization;
using System.Security.Cryptography.X509Certificates;

public class Program
{
    public static int Square(int x)
    {
        return x * x;
    }
    public static int num = 5;

    public static void Main()
    {
        System.Console.WriteLine("Hello World!");
        public static int square = Square(num);
        System.Console.WriteLine($"{square}");
    }
}
