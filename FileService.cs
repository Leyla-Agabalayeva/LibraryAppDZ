using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryApp
{
   public class FileService
    {
        public static string filePath = "records.txt";

         public static void Save(Operation op)
        {
            File.AppendAllText(filePath, op.ToFileString() + "\n");
        }

        public static List<string> ReadAll()
        {
            if (!File.Exists(filePath))
                return new List<string>();

            return new List<string>(File.ReadAllLines(filePath));
        }

    }
}
