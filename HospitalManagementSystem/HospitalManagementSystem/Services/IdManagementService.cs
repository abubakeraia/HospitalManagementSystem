using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem.Services
{
    public static class IdManagementService
    {
        //ID numbers start at 10001
        private static int _lastId = 10000;

        //idFile is a txt file containing only 1 number on a single line, 
        //used to keep track of the last assigned ID number
        private static readonly string idFile = "../SystemData/IdFile.txt";

        static IdManagementService() 
        {
            if (File.Exists(idFile))
            {
                if (int.TryParse(File.ReadAllText(idFile), out int savedId))
                {
                    _lastId = savedId;
                }
            } else
            {
                File.WriteAllText(idFile, _lastId.ToString());
            }
        }

        public static int GenerateUserId()
        {
            _lastId++;
            saveLastId();
            return _lastId;
        }

        private static void saveLastId()
        {
            File.WriteAllText(idFile, _lastId.ToString());
        }
    }
}
