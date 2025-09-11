using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem.Models
{
    public class Address
    {
        public string? StreetNumber { get; set; }
        public string? StreetName { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public Address() { }

        public Address (string streetNumber, string streetName, string city, string state)
        {
            StreetNumber = streetNumber;
            StreetName = streetName;
            City = city;
            State = state;
        }

        public override string ToString()
        {
            return ($"{StreetNumber} {StreetName}, {City}, {State}");
        }
    }
}
