using HospitalManagementSystem.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem.UI
{
    public static class LoginMenu
    {
        public static bool Run(out int? successfulId)
        {
            PrintLoginMenuHeader();

            int attempts = 0;
            while (true)
            {
                if (attempts > 3) 
                {
                    Console.WriteLine("You have entered incorrect credentials too many times.");
                    Console.WriteLine("Please try again later!");
                    Console.WriteLine("Exiting Hospital Management System...");
                    successfulId = null;
                    return false;
                }

                var result = Login(out var id);
                if (result)
                {
                    successfulId = id;
                    return true;
                }
                else
                {
                    attempts ++;
                }
            }
        }

        public static bool Login(out int? successfulId)
        {
            (int, string) loginCredentials = InputHandlingService.ReadUserCredentials();
            var loginResult = CredentialsService.VerifyUserCredentials(loginCredentials.Item1, loginCredentials.Item2);
            if (!loginResult)
            {
                Console.WriteLine("Invalid Credentials");
                successfulId = null;
                return false;
            }
            Console.WriteLine("Valid Credentials");
            successfulId = loginCredentials.Item1;
            return true;
        }

        private static void PrintLoginMenuHeader()
        {
            Console.Clear();
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("|   DOTNET Hospital Management System   |");
            Console.WriteLine("|---------------------------------------|");
            Console.WriteLine("|                 Login                 |");
            Console.WriteLine("|---------------------------------------|\n");
        }
    }
}
