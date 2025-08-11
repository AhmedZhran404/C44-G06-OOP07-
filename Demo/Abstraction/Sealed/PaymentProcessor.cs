using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Abstraction.Sealed
{
    sealed class PaymentProcessor
    {

        public void ProcessPayment(decimal amount) 
        {
            Console.WriteLine($"Amount : {amount}");
        }



    }


    //class MyPaymentPRocessor : PaymentProcessor
    //{
    //    public new void ProcessPayment(decimal amount)
    //    {
    //        Console.WriteLine($"Amount : {amount + 20}");
    //    }
    //}
}
