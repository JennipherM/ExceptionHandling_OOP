using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExceptionHandling
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var loopFlag = true;

            while (loopFlag)
            {
                try
                {
                    Console.WriteLine("\nNumber Divider");
                    Console.Write("Enter an integer: ");
                    var firstNum = int.Parse(Console.ReadLine());

                    Console.Write("\nEnter another integer: ");
                    var secondNum = int.Parse(Console.ReadLine());

                    var result = firstNum / secondNum;
                    Console.WriteLine($"Result = {result}");
                }
                catch (FormatException ex)
                {
                    Console.WriteLine($"\n{ex.Message}");
                }
                catch (DivideByZeroException ex)
                {
                    Console.WriteLine("\nCan't divide by 0");
                    Console.WriteLine(ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("\nSomething went wrong:");
                    Console.WriteLine(ex.Message);
                }
                // will run no matter what
                finally 
                {
                    Console.WriteLine("Thanks for playing");
                }
            }
        }
    }
}
