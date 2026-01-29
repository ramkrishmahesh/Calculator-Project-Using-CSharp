using System;
using System.Globalization;
namespace PersonalCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
           
            double firstNumber;
            double secondNumber;
            int choice;

            // Welcome message
            Console.WriteLine("Welcome to Your Personal Calculator!");
            Console.WriteLine("===================================");

            // Add this inside your Main method, replacing the TODO comment
            Console.WriteLine("Please enter your first number:");
            firstNumber = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.WriteLine("Please enter your second number:");
            secondNumber = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            
            Console.WriteLine($"You entered: {firstNumber} and {secondNumber}");

            // Add after collecting the two numbers
            Console.WriteLine("\nChoose an operation:");
            Console.WriteLine("1. Addition (+)");
            Console.WriteLine("2. Subtraction (-)");
            Console.WriteLine("3. Multiplication (*)");
            Console.WriteLine("4. Division (/)");
            Console.WriteLine("5. Modulus (%)");
            Console.Write("Enter your choice (1-5): ");

            choice =int.Parse(Console.ReadLine());

            /*
             * Coursera code is as follows:
             * double result = 0;
             * string operator = "";
             *
             */

            if (choice == 1)
            {
                // Coursera code example is as follows:
                /*
                 * result = firstNumber + secondNumber;
                 * opetaor = "+";
                 *
                 * This is the same for all the operations: -, /,% etc.    
                 *
                 */
                Console.WriteLine($"\nResult: {firstNumber} + {secondNumber} = {firstNumber + secondNumber}");
            }
            else if (choice == 2)
            {
                Console.WriteLine($"\nResult: {firstNumber} - {secondNumber} = {firstNumber - secondNumber}");
            }
            else if (choice == 3)
            {
                Console.WriteLine($"\nResult: {firstNumber} * {secondNumber} = {firstNumber * secondNumber}");
            }
            else if (choice == 4)
            {
                if (secondNumber != 0)
                {
                    Console.WriteLine($"\nResult: {firstNumber} / {secondNumber} = {firstNumber / secondNumber}");
                }
                else
                {
                    Console.WriteLine("\nError: Division by zero is not allowed.");
                }
            }
            else if (choice == 5)
            {
                Console.WriteLine($"\nResult: {firstNumber} % {secondNumber} = {firstNumber % secondNumber}");
            }
            else
            {
                Console.WriteLine("\nInvalid choice. Please restart the program and select a valid operation.");
            }


            Console.WriteLine("Thank you for using the calculator!");
            Console.ReadLine();
        }
    }
}
