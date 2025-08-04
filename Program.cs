using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Act.List8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>();

                Console.WriteLine("Enter 10 numbers:");

                while (numbers.Count < 10)
                {
                    Console.Write($"Number {numbers.Count + 1}: ");
                    string input = Console.ReadLine();

                    if (int.TryParse(input, out int num))
                    {
                        numbers.Add(num);
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Please enter a valid number.");
                    }
                }

                List<int> filtered = numbers.Where(n => n > 50).ToList();

                Console.WriteLine("\n--- Number Filter Summary ---");
                Console.WriteLine($"Total numbers entered: {numbers.Count}");
                Console.WriteLine($"Numbers greater than 50: {filtered.Count}");

                Console.WriteLine("\nFiltered Numbers:");
                foreach (int num in filtered)
                {
                    Console.WriteLine(num);
                }
            
        }

    }
}

