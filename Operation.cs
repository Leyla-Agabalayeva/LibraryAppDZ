using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryApp
{
   public abstract class Operation
    {
        public string BookName;
        public string Author;
        public int Quantity;
        public DateTime Date;
        public OperationType Type;

        public abstract string ToFileString();
    }
}
