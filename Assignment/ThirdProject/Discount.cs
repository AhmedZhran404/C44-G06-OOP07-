using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.ThirdProject
{
    abstract class Discount
    {
        public abstract string? NameOfDiscount { get; set; }

        public abstract decimal CalculateDiscount(decimal price, int quantity);
    }
}
