using HospitalManagementSystem.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem.Models
{
    public class Admin : User
    {
        public Admin (string firstName, string lastName, string email, string phone, Address address) :
            base (firstName, lastName, email, phone, address) 
        {
        }

        public override void MainMenu()
        {
            MenuHandlingService.PrintUserMenuHeader(this);

            Console.WriteLine($"Welcome to DOTNET Hospital Management System {FirstName} {LastName}\n");

            Console.WriteLine("Please choose an option:");
            Console.WriteLine("1. List all doctors");
            Console.WriteLine("2. Check doctor details");
            Console.WriteLine("3. List all patients");
            Console.WriteLine("4. Check patient details");
            Console.WriteLine("5. Add doctor");
            Console.WriteLine("6. Add patient");
            Console.WriteLine("7. Logout");
            Console.WriteLine("8. Exit");
        }

        public override string ToString()
        {
            return ($"{FirstName} {LastName} | {Email} | {Phone}");
        }
    }
}
