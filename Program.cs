using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp8
{
    internal class Program
    {
        static void Task1()
        {
            Console.Write("Enter the number of days: ");
            int days = int.Parse(Console.ReadLine());

            int totalSteps = 0;
            int above10k = 0;

            for (int i = 1; i <= days; i++)
            {
                Console.Write("Enter steps for day: ");
                int steps = int.Parse(Console.ReadLine());

                totalSteps += steps;

                if (steps > 10000)
                    above10k++;
            }

            Console.WriteLine("Results");
            Console.WriteLine("Total steps:" + totalSteps);
            Console.WriteLine("Days above 10,000 steps:" + above10k);
        }
        static void Task2()
        {
            Console.Write("Enter the number of students: ");
            int students = int.Parse(Console.ReadLine());

            int sum = 0;
            int passed = 0;
            int highest = 0;

            for (int i = 1; i <= students; i++)
            {
                Console.Write("Enter grade for student: ");
                int grade = int.Parse(Console.ReadLine());

                sum += grade;

                if (grade >= 55)
                    passed++;

                if (grade > highest)
                    highest = grade;
            }

            double average = (double)sum / students;

            Console.WriteLine("Results");
            Console.WriteLine("Average grade:" + average);
            Console.WriteLine("Number of students who passed:" + passed);
            Console.WriteLine("Highest grade:" + highest);
        }
        static void Task3()
        {
            Console.WriteLine("Enter products amount");
            int amountProduct = int.Parse(Console.ReadLine());
            int total = 0;
            bool isProd100 = false;
            int min = 0;

            for(int i = 0; i < amountProduct; i++)
            {
                Console.WriteLine("Enter the price of product #" + (i + 1) + ":");
                int prodPrice= int.Parse(Console.ReadLine());
                total += prodPrice;
                if (prodPrice > 100) isProd100 = true;
                if (i == 0 || prodPrice <min) min = prodPrice;
            }
            Console.WriteLine("total sum: " + total);
            Console.WriteLine("is product more than a 100:" + isProd100);
            Console.WriteLine("min price:" + min); 
        }
        static void Main(string[] args)
        {
            Task1();
            Task2();
            Task3();
        }
    }
}
