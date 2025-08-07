using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity_8_String_Length_Analyzer
{
    internal class Program
    {
        private static int i;
        static void Main(string[] args)
        {
            string[] passwords = new string[4];

            Console.WriteLine("Enter 4 passwords to validate:");

            for (int i = 0; i < passwords.Length; i++)
            {
                Console.Write($"Password {i + 1}: ");
                passwords[i] = Console.ReadLine();
            }

            Console.WriteLine("\nPassword Validation Results:");

            {
                bool hasMinLength = passwords[i].Length >= 6;
                bool hasUpperCase = false;

                foreach (char c in passwords[i])
                {
                    if (char.IsUpper(c))
                    {
                        hasUpperCase = true;
                        break;
                    }
                }

                string result = (hasMinLength && hasUpperCase) ? "Valid" : "Invalid";

                Console.WriteLine($"Password {i + 1}: {result}");
                Console.WriteLine($"\tLength: {(hasMinLength ? "OK" : "Too short")}");
                Console.WriteLine($"\tUppercase: {(hasUpperCase ? "Found" : "Missing")}");
            }
        }
    }
}
