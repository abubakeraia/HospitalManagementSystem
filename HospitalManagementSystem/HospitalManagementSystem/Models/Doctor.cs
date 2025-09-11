using HospitalManagementSystem.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem.Models
{
    public class Doctor : User
    {
        public List<Patient> Patients;

        public Doctor (string firstName, string lastName, string email, string phone, Address address) :
            base(firstName, lastName, email, phone, address)
        {
            Patients = new List<Patient> ();
        }

        public override void MainMenu()
        {
            MenuHandlingService.PrintUserMenuHeader(this);

            Console.WriteLine($"Welcome to DOTNET Hospital Management System {FirstName} {LastName}\n");

            Console.WriteLine("Please choose an option:");
            Console.WriteLine("1. List Doctor Details");
            Console.WriteLine("2. List patients");
            Console.WriteLine("3. List appointments");
            Console.WriteLine("4. Check particular patient");
            Console.WriteLine("5. List appointments with patient");
            Console.WriteLine("6. Logout");
            Console.WriteLine("Exit");
        }

        public override string ToString()
        {
            return ($"{FirstName} {LastName} | {Email} | {Phone} | {Address?.ToString()}");
        }
    }
}
