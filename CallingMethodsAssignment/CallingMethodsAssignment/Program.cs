using CallingMethodsAssignment;
using System; // Required for Console input/output

class Program
{
    static void Main()
    {
        // Create an instance of the MathOperations class so we can call its methods
        MathOperations mathOps = new MathOperations();

        // Ask the user to enter an integer
        Console.Write("Enter an integer: ");

        // Try to read and parse the user input safely
        string? input = Console.ReadLine(); // Read input as string
        int number; // Variable to store parsed integer

        // Validate that the input is an integer
        if (!int.TryParse(input, out number))
        {
            // If parsing fails, display an error and exit
            Console.WriteLine("Invalid input. Please enter a valid integer.");
            return; // Exit program early
        }

        // Call the Square method and display the result
        int squared = mathOps.Square(number);
        Console.WriteLine($"Square of {number} is: {squared}");

        // Call the Cube method and display the result
        int cubed = mathOps.Cube(number);
        Console.WriteLine($"Cube of {number} is: {cubed}");

        // Call the AddTen method and display the result
        int plusTen = mathOps.AddTen(number);
        Console.WriteLine($"{number} plus 10 is: {plusTen}");

        // End of program
        Console.WriteLine("Math operations completed.");
    }
}

