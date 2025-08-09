using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_4_list
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> birthYears = new List<string>();
            List<int> validYears = new List<int>();
            int currentYear = DateTime.Now.Year;

            Console.WriteLine("Enter 5 birth years:");
            while (validYears.Count < 5)
            {
                string input = Console.ReadLine();
                if (int.TryParse(input, out int year))
                {
                    validYears.Add(year);
                }
                else Console.WriteLine("Invalid. Enter numeric year.");
            }

            foreach (int year in validYears)
            {
                int age = currentYear - year;
                string category = age < 18 ? "Minor" : age < 60 ? "Adult" : "Senior";
                Console.WriteLine($"Birth Year: {year} -> Age: {age} -> {category}");
            }
        }
    }
}
