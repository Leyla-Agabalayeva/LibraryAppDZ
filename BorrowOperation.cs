using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryApp
{
    class BorrowOperation : Operation
    {
        public BorrowOperation(string book, string author, int qty)
        {
            BookName = book;
            Author = author;
            Quantity = qty;
            Date = DateTime.Now;
            Type = OperationType.BORROW;
        }

        public override string ToFileString()
        {
            return $"{BookName}|{Author}|{Quantity}|{Date}|BORROW";
        }
    }
}
