using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HospitalManagementSystem.Services;

namespace HospitalManagementSystem.Models
{
    public class Patient : User
    {
        public Doctor? CurrentDoctor { get; set; }

        public Patient(string firstName, string lastName, string email, string phone, Address address) :
            base (firstName, lastName, email, phone, address)
        {
        }

        public override void MainMenu()
        {
            MenuHandlingService.PrintUserMenuHeader(this);

            Console.WriteLine($"Welmcome to DOTNET Hospital Management System {FirstName} {LastName}\n");
            Console.WriteLine("Please choose an option:");
            Console.WriteLine("1. List Patient Details");
            Console.WriteLine("2. List My Doctor Details");
            Console.WriteLine("3. List All Appointments");
            Console.WriteLine("4. Book Appointment");
            Console.WriteLine("5. Exit to login");
            Console.WriteLine("6. Exit System");
        }

        public override string ToString()
        {
            return ($"{FirstName} {LastName} | {Email} | {CurrentDoctor} | {Phone} | {Address?.ToString()}");
        }
    }
}
