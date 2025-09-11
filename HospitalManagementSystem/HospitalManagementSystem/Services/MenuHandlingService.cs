using HospitalManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem.Services
{
    public static class MenuHandlingService
    {
        public static void PrintUserMenuHeader(User user)
        {
            switch (user)
            {
                case Patient patient:
                    Console.Clear();
                    Console.WriteLine("----------------------------------------");
                    Console.WriteLine("|   DOTNET Hospital Management System   |");
                    Console.WriteLine("|---------------------------------------|");
                    Console.WriteLine("|             Patient Menu              |");
                    Console.WriteLine("|---------------------------------------|\n");
                    break;
                case Doctor doctor:
                    Console.Clear();
                    Console.WriteLine("----------------------------------------");
                    Console.WriteLine("|   DOTNET Hospital Management System   |");
                    Console.WriteLine("|---------------------------------------|");
                    Console.WriteLine("|              Doctor Menu              |");
                    Console.WriteLine("|---------------------------------------|\n");
                    break;
                case Admin admin:
                    Console.Clear();
                    Console.WriteLine("----------------------------------------");
                    Console.WriteLine("|   DOTNET Hospital Management System   |");
                    Console.WriteLine("|---------------------------------------|");
                    Console.WriteLine("|           Administrator Menu          |");
                    Console.WriteLine("|---------------------------------------|\n");
                    break;
                default:
                    Console.WriteLine("Cannot recognise user type.");
                    break;
            }
        }

    }
}
