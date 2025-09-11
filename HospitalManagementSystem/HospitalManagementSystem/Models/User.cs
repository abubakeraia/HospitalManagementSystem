using HospitalManagementSystem.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem.Models
{
    public abstract class User
    {
        public User (string firstName, string lastName, string email, string phone, Address address) 
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Phone = phone;
            Address = address;
            this.Id = IdManagementService.GenerateUserId ();
        }

        public int Id { get;  set; } //readonly, ID Autogen
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public Address? Address { get; set; }
        public string? Phone { get; set; }
        public string? Password { get; set; } //adjust access 

        public abstract void MainMenu();

        public abstract override string ToString();
    }
}
