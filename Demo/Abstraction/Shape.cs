using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Abstraction
{
    // Abstractions: Is A Partial Implementation For Other Class
    //             : Is A Container For The Common Code [Fully Implemented Memeber] , [Abstract Member] Among Many Class
    //             : You Can't Create An Object From Abstract Class [Its Not Fully Implementation]
    abstract class Shape
    {

        // What Can Write Inside Abstract Class ?
        // (1) Attributes (2)Properties (3) Functions (4) Events
        // (5) Abstract Properties (6) Absrtact Methods

        public decimal Dim01 { get; set; } // Fully Implemented , Not Signature
        public decimal Dim02 { get; set; } // Fully Implemented , Not Signature

        protected Shape(decimal Dim01 , decimal Dim02)
        {

            this.Dim01 = Dim01;
            this.Dim02 = Dim02; 
            
        }



        // Abstract Property
        public abstract decimal perimeter {get;}

        // Abstract Method
        public abstract decimal CalcArea();

    }

    abstract class RectBase : Shape
    {

        protected RectBase(decimal Dim01 , decimal Dim02) : base(Dim01 , Dim02)
        {
            
        }

        public override decimal CalcArea()
        {
            return Dim01 * Dim02;
        }

    }


    // Concrete Class --> Busniss Object
    class Rect : RectBase
    {

        public Rect( decimal Dim01 , decimal Dim02 ) : base(Dim01, Dim02)
        {
            
        }

        public override decimal perimeter { 
            get 
            {
                return (Dim01 + Dim02) * 2;
            }
        }

      

    }

    // Concrete
    class Square : RectBase
    {

        public Square(int Dim) : base(Dim , Dim)
        {
            this.Dim01 = this.Dim02 = Dim;
        }

        public override decimal perimeter { 
            get 
            {
                return Dim01 * 4;
            } 
        }

    }

    class Circle : Shape /*, IDraw2D , IDraw3D*/
    {
        public Circle(decimal radis) : base(radis , radis)
        {
            this.Dim01 = radis;
        }

        public override decimal perimeter { 
            get
            {
                return 2 * 3.14m * this.Dim01;
            } 
        }

        public override decimal CalcArea()
        {
            return  3.14m * this.Dim01 * this.Dim01;
        }

        /// void IDraw2D.Draw2D()
        /// {
        ///     throw new NotImplementedException();
        /// }
        /// 
        /// void IDraw3D.Draw3D()
        /// {
        ///     throw new NotImplementedException();
        /// }
    }


    class Triangle : Shape
    {
        public Triangle(decimal Dim01 , decimal Dim02 , decimal Dim03 ) : base(Dim01 , Dim02)
        {
         
            this.Dim03 = Dim03;
            
        }
        public decimal Dim03 { get; set; }
        public override decimal perimeter => throw new NotImplementedException();

        public override decimal CalcArea()
        {
            throw new NotImplementedException();
        }
    }


    /// interface IDraw2D
    /// {
    ///     void Draw2D();
    /// }
    /// 
    /// interface IDraw3D
    /// {
    ///     void Draw3D();
    /// }

    #region recap Virtual Method And Property
    class Parent
    {
        protected int salary;
        public virtual int Salary
        {
            get
            {
                return salary;
            }
            set { salary = value < 5000 ? 5000 : value; }
        }


        public virtual void Print()
        {
            Console.WriteLine("I Am Parent");
        }
    }
    class Child : Parent
    {

        public override int Salary
        {
            get { return base.Salary; }
            set { base.Salary = value + 2000; }
        }


        public override void Print()
        {
            Console.WriteLine("I am Child");
        }


    }

    #endregion
}
