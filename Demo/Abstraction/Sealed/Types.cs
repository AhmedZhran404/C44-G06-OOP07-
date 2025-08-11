using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Abstraction.Sealed
{
    class Parent
    {
        public virtual int Salary { get; set; }
    
        public virtual void Print()
        {
            Console.WriteLine("I am Parent");
        }
    }

    class Child : Parent
    {
        public sealed override int Salary
        {
            get { return Salary; }
            set { Salary = value < 5000 ? 5000 : value; }
        }

        // Sealed Method
        sealed public override void Print()
        {
            Console.WriteLine("I Am Child");
        }

    }
    // Sealed Class
    sealed class GrandChild : Child
    {

         public new int Salary
         {
             get { return Salary; }
             set { Salary = value < 6000 ? 6000 : value; }
         }

        //public override void Print()
        //{
        //    Console.WriteLine("I Am Child");
        //}
    }
    

}
