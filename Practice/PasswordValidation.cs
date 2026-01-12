using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class PasswordValidation
    {
        public void PasswordValidationHUB()
        {
            PasswordValidationSetup();

        }
        public void PasswordValidationMenu()
        {
            Console.WriteLine("***********************************************************");
            Console.WriteLine("Welcome to Password Validator");
            Console.WriteLine("Rules:");
            Console.WriteLine("- At least 8 characters");
            Console.WriteLine("- Uppercase and lowercase letters");
            Console.WriteLine("- At least one digit");
            Console.WriteLine("- At least one special character");
            Console.WriteLine("***********************************************************");
        }

        public bool PasswordValidationSetup()
        {
            string userPassword = "";

            bool loopToggle = true;
            while (loopToggle)
            {
                Console.Clear();
                PasswordValidationMenu();

                Console.Write("Password: ");
                Console.WriteLine(new string('*', userPassword.Length));
                Console.WriteLine();

                string passwordReport = PasswordValidationFunction(userPassword);
                if (passwordReport == "Password is valid!")
                {
                    Console.WriteLine("Your password is valid!");
                    Thread.Sleep(2000);
                    break;
                }

                Console.WriteLine(passwordReport);

                ConsoleKeyInfo key = Console.ReadKey(true);

                    if (!char.IsControl(key.KeyChar))
                    userPassword += key.KeyChar;
            }
            return true;
        }

        public string PasswordValidationFunction(string userPassword)
        {
            string passwordReport = userPassword switch
            {
                _ when userPassword.Length < 8 => "Password must be at least 8 characters long.",
                _ when !userPassword.Any(char.IsUpper) => "Password must contain at least one uppercase letter.",
                _ when !userPassword.Any(char.IsLower) => "Password must contain at least one lowercase letter.",
                _ when !userPassword.Any(char.IsDigit) => "Password must contain at least one digit.",
                _ when !userPassword.Any(ch => !char.IsLetterOrDigit(ch)) => "Password must contain at least one special character.",
                _ => "Password is valid!"
            };
            return passwordReport;
        }
    }
}
