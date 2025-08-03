// See https://aka.ms/new-console-template for more information

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Triangle Type Identifier\n");

        double side1 = ReadSide("Enter length of side 1: ");
        double side2 = ReadSide("Enter length of side 2: ");
        double side3 = ReadSide("Enter length of side 3: ");

        if (!IsValidTriangle(side1, side2, side3))
        {
            Console.WriteLine("The provided sides do not form a valid triangle.");
            return;
        }

        if (side1 == side2 && side2 == side3)
        {
            Console.WriteLine("The triangle is Equilateral.");
        }
        else if (side1 == side2 || side2 == side3 || side1 == side3)
        {
            Console.WriteLine("The triangle is Isosceles.");
        }
        else
        {
            Console.WriteLine("The triangle is Scalene.");
        }
    }

    static double ReadSide(string prompt)
    {
        double side;
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (double.TryParse(input, out side) && side > 0)
            {
                return side;
            }
            Console.WriteLine("Invalid input. Please enter a positive number.");
        }
    }

    static bool IsValidTriangle(double a, double b, double c)
    {
        // Triangle inequality theorem
        return (a + b > c) && (a + c > b) && (b + c > a);
    }
}
