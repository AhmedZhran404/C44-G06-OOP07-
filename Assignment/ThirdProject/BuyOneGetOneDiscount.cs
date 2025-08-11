using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.ThirdProject
{
    internal class BuyOneGetOneDiscount : Discount
    {
        public override string? NameOfDiscount { get ; set; }


        public BuyOneGetOneDiscount()
        {
            this.NameOfDiscount = "BuyOneGetOneDiscount";
        }

        public override decimal CalculateDiscount(decimal price, int quantity)
        {
           // Discount Amount = (Price / 2)×(Quantity÷2) 

            if(quantity > 1)
            {
                return (decimal)((int)price / 2) * (quantity / 2); // 50 * 2 = 100
            }
            
            return 0;
        }
    }
}
