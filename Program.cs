using System;
using System.Linq.Expressions;
namespace LAB05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Computer computer1 = new Computer("Intel Core", 8, 256, 1300);
            
            computer1.Ram = 1024;



            Computer computer2 = new Computer("AMD Ryzen", 16, 1000, 1300);
            computer2.PrintComputerInfo();

            Console.WriteLine($"Компьютер 2:  {computer2.IsGamingReady()}");
        }
    }
}
