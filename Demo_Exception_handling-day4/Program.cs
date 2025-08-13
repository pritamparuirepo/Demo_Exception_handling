using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Exception_handling_day4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the Exception Handling Demo!");
            //  Exception exp = new Exception("This is a custom exception message.");
            // exception is my base clas for all types of exceptions.
            try
            {
                //takin two numbers from user to check division by zero exception
                //Console.Write("Enter the first number: ");
                //int num1 = Convert.ToInt32(Console.ReadLine());
                //Console.Write("Enter the second number: ");
                //int num2 = Convert.ToInt32(Console.ReadLine());
                //// Performing division operation
                //int result = num1 / num2;
                //Console.WriteLine($"result = {result}");

                //// array out of bound exception
                //int[] numbers = { 1, 2, 3 };
                //Console.WriteLine("Accessing an element outside the bounds of the array:");
                //Console.WriteLine(numbers[5]); // This will throw an IndexOutOfRangeException
            }
            catch (DivideByZeroException ex)
            {
                // Catching specific exception for division by zero
                Console.WriteLine("Error: Division by zero is not allowed.");
                Console.WriteLine($"Exception Message: {ex.Message}");
            }
            catch (IndexOutOfRangeException ex)
            {
                // Catching specific exception for array index out of bounds
                Console.WriteLine("Error: Attempted to access an index outside the bounds of the array.");
                Console.WriteLine($"Exception Message: {ex.Message}:");
                Console.WriteLine("exception details: " + ex.StackTrace);
            }
            catch (Exception ex)
            {
                // Catching general exceptions
                Console.WriteLine("An error occurred:");
                Console.WriteLine($"Exception Message: {ex.Message}");
            }


            finally
            {
                // This block will always execute, regardless of whether an exception occurred or not
                Console.WriteLine("Thank you for using the Exception Handling Demo!");
            }

            //Step 1: We are creating an instance of OrderProcessor class
            OrderProcessor orderProcessor = new OrderProcessor();
            //Step 2: We are calling the PlaceOrder method with productId, Quantity and orderAmount
            orderProcessor.PlaceOrder("Smart phone", 2, 1000.00m);
            orderProcessor.PlaceOrder("Gaming PC", -1, 2000.00m);
            orderProcessor.PlaceOrder("Gaming PC", 2, 2000.00m);
            orderProcessor.PlaceOrder("Smart Watch", 1, 500.00m);
            Console.WriteLine();
            //Console.WriteLine("code completed successfully.");

        }
    }
}

