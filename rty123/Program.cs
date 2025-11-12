using System;

namespace rty123
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("skriv 5 heltal");
            Console.WriteLine("Skriv heltal 1:");
            int tal1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Skriv heltal 2:");
            int tal2 = int.Parse(Console.ReadLine());
            Console.WriteLine("Skriv heltal 3:");
            int tal3 = int.Parse(Console.ReadLine());
            Console.WriteLine("Skriv heltal 4:");   
            int tal4 = int.Parse(Console.ReadLine());
            Console.WriteLine("Skriv heltal 5:");   
            int tal5 = int.Parse(Console.ReadLine());   
            int sum = tal1 + tal2 + tal3 + tal4 + tal5;
            Console.WriteLine("Summan av de fem talen är: " + sum);







        }
    }
}