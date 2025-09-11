using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace HospitalManagementSystem.Services
{
    public static class InputHandlingService
    {
        public static (int, string) ReadUserCredentials()
        {
            var userId = ReadUserId();
            var userPassword = ReadUserPassword();
            return (userId, userPassword);
        }

        private static int ReadUserId()
        {
            var rawUserId = string.Empty;
            while (true)
            {
                Console.Write("ID: ");
                rawUserId = Console.ReadLine();
                if (!CheckValidId(rawUserId, out int id))
                {
                    Console.WriteLine("Please enter a valid ID!\n");
                    continue;
                }
                return id;
            }
        }

        private static string ReadUserPassword()
        {
            string password = string.Empty ;
            while (true)
            {
                Console.Write("Password: ");
                password = ReadMaskedPassword();
                Console.WriteLine();

                if (!CheckValidPassword(password))
                {
                    Console.WriteLine("Please enter a valid password!\n");
                    continue;
                }
                return password;
            }
        }

        private static string ReadMaskedPassword()
        {
            var password = string.Empty;
            ConsoleKey key = ConsoleKey.None;

            while (key != ConsoleKey.Enter)
            {
                var keyInput = Console.ReadKey(intercept: true);
                key = keyInput.Key;

                if (key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password = password[..^1];
                    Console.Write("\b \b");
                } else if (!char.IsControl(keyInput.KeyChar))
                {
                    password += keyInput.KeyChar;
                    Console.Write("*");
                }
            }
            return password;
        }

        public static bool CheckValidId(string? input, out int id)
        {
            id = 0;

            if (string.IsNullOrWhiteSpace(input)) { return false; }

            string idTrimmed = input.Trim();
            if (idTrimmed.Length > 8 || idTrimmed.Length < 5)
            {
                return false;
            }

            if (!Regex.IsMatch(idTrimmed, @"^\d+$")) { return false; }

            return int.TryParse(idTrimmed, out id);
        }

        public static bool CheckValidPassword(string input) 
        { 
            if (string.IsNullOrWhiteSpace(input)) { return false; }

            if (input.Length < 8) { return false; }

            return true;
        }

        public static bool CheckValidEmail(string input) 
        { 
            if (string.IsNullOrWhiteSpace (input)) { return false; }

            return Regex.IsMatch(input.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }
    }
}
