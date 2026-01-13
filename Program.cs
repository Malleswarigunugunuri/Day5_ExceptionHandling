using System;

namespace ExceptionHandling
{
    // Custom exception
    public class DailyLimitExceededException : Exception
    {
        public DailyLimitExceededException(string message) : base(message)
        {
        }
    }

    // Business logic class
    public class BankAccount
    {
        private decimal dailyLimit = 1000;
        private decimal totalTransactionsToday = 0;

        public void MakeTransaction(decimal amount)
        {
            if (totalTransactionsToday + amount > dailyLimit)
            {
                throw new DailyLimitExceededException("Daily transaction limit exceeded.");
            }

            totalTransactionsToday += amount;
            Console.WriteLine($"Transaction of {amount:C} completed successfully. " +
                             $"Remaining limit: {(dailyLimit - totalTransactionsToday):C}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");
            Console.WriteLine("Here is an example of Exception Handling in C#.NET");
            Console.WriteLine();

            // --- Simple division example with exception handling ---
            while (true)
            {
                try
                {
                    Console.Write("Enter a number to divide 100 by: ");
                    int number = Convert.ToInt32(Console.ReadLine());
                    int result = 100 / number;

                    Console.WriteLine($"Result = {result}");
                    Console.WriteLine();
                    break;
                }
                catch (DivideByZeroException)
                {
                    Console.WriteLine("Error: Cannot divide by zero!");
                    Console.WriteLine("Please enter a non-zero number.\n");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: Please enter a valid number!\n");
                }
            }

            // --- BankAccount example with custom exception ---
            Console.WriteLine("=== Bank Account Transaction Example ===\n");

            BankAccount account = new BankAccount();

            try
            {
                account.MakeTransaction(400);
                account.MakeTransaction(500);
                account.MakeTransaction(200);     // ← this will throw custom exception
            }
            catch (DailyLimitExceededException ex)
            {
                Console.WriteLine("\nERROR: " + ex.Message);
            }

            Console.WriteLine("\nExecution completed. Thank you!");
            Console.WriteLine("Press any key to close...");
            Console.ReadKey();
        }
    }
}