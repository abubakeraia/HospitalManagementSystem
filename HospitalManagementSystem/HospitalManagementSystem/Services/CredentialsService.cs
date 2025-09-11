using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem.Services
{
    public class CredentialsService
    {
        //private static readonly string _credentialsRecords = "..\\SystemData\\Records\\Credentials.txt";
        private static readonly string _credentialsRecords = "C:\\Users\\aiaa\\source\\repos\\HospitalManagementSystem\\HospitalManagementSystem\\SystemData\\Records\\Credentials.txt";

        public static bool VerifyUserCredentials(int id, string password)
        {
            //Console.WriteLine("Credential verification has begun..."); //DEBUG
            //Console.WriteLine(_credentialsRecords);

            if (!File.Exists(_credentialsRecords)) 
            {
                Console.WriteLine("System Credentials records not found!");
                return false; 
            }

            foreach (var line in File.ReadLines(_credentialsRecords))
            {
                var record = line?.Trim();
                if (string.IsNullOrWhiteSpace(record)) { continue; }
                if (record.StartsWith("#")) { continue; }

                var recordParts = record.Split('|');

                if (recordParts.Length < 2) { continue; }

                if (!int.TryParse(recordParts[0].Trim(), out var retrievedId))
                {
                    continue;
                }

                var retrievedPassword = recordParts[1].Trim();

                //Console.WriteLine(retrievedId); //DEBUG
                //Console.WriteLine(retrievedPassword);  //DEBUG

                if (retrievedId == id && string.Equals(password, retrievedPassword, StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        public static bool UpdateUserCredentials(int id, string password, string newPassword) 
        {
            return true; 
        }
    }
}
