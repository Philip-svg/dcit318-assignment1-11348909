using System;

namespace GradeCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the Grade Calculator!");
            
            // Prompt user for input
            Console.Write("Please enter a numerical grade between 0 and 100: ");
            
            // Read input and validate
            if (double.TryParse(Console.ReadLine(), out double grade) && grade >= 0 && grade <= 100)
            {
                // Calculate letter grade
                string letterGrade;
                if (grade >= 90)
                    letterGrade = "A";
                else if (grade >= 80)
                    letterGrade = "B";
                else if (grade >= 70)
                    letterGrade = "C";
                else if (grade >= 60)
                    letterGrade = "D";
                else
                    letterGrade = "F";

                // Display result
                Console.WriteLine($"\nYour numerical grade: {grade:F1}");
                Console.WriteLine($"Your letter grade: {letterGrade}");
            }
            else
            {
                Console.WriteLine("\nError: Please enter a valid numerical grade between 0 and 100.");
            }

            // Keep console window open
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
