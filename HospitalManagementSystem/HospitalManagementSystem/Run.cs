// See https://aka.ms/new-console-template for more information
using HospitalManagementSystem.Services;
using System.ComponentModel.DataAnnotations;
using HospitalManagementSystem.UI;

while (true)
{
    var loginResult = LoginMenu.Run(out var id); //entry point

    if (!loginResult) { break; } //temp

    if (loginResult) 
    { 
        Console.WriteLine("SUCCESS");  break; }
}
