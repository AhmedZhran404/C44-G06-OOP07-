using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.ThirdProject
{
    internal class FlatDiscount : Discount
    {
        public override string? NameOfDiscount { get; set; }

        public decimal FlatAmount { get; set; }
        public FlatDiscount(decimal flatAmount)
        {
            this.FlatAmount = flatAmount;
            this.NameOfDiscount = "FlatDiscount";
        }
        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            // Formula: Discount Amount=Flat Amount×min(Quantity,1)
            return Math.Min(quantity, 1) * FlatAmount;
        }
    }
}
