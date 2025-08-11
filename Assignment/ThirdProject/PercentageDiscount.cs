using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.ThirdProject
{
    internal class PercentageDiscount : Discount
    {
        public decimal DiscountPercentage { get; set; }
        public override string? NameOfDiscount {get; set;}

      

        public PercentageDiscount(decimal discountPercentage)
        {
            this.NameOfDiscount = "PercentageDiscount";

            this.DiscountPercentage = discountPercentage;    
        }

        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            //  Formula: Discount Amount=Price×Quantity×(Percentage/100) 

            return price * quantity * (DiscountPercentage / 100);

        }
    }
}
