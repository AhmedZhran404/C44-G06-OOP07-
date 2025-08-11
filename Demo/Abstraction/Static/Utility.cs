
namespace Demo.Abstraction.Static
{
    // Static Class: is a Just Constainer For Class Member [Attributes , PRoperty , Constructor , Methods , Constance]
    // You Can't Create Object From This (Helper Method)
    // No Inheritance For This Class

    internal static class Utility
    {
        

        // Class Member Attribute: Static Attribute
        ///private static readonly  double pi = default;
        /// CLR Will Initialize Each And Every Static Attribute With Its DataType
        /// Default Value Before The First Usage Of The Class
        /// use Of Class : 1) Call static Property 
        ///                2) Call Static Method
        ///                3) Create Object From This Class OR Any Class Inherit From It
      
        // 2.Constant
        private const double pi = 3.14;


        /// Class Member Property: Static Property
        /// Must Deal With One Of The Following 
        /// 1) Static Attribute
        /// 2) Constant
        public static double PI
        {
            get { return pi; }
        }

        // Object Member Constructor: [Non-static Constructor]
        //public Utility(int x , int y)
        //{
        //    this.X = x;
        //    this.Y = y;
        //    // pi = 3.14; is not the right place fo initializing the static Attribute
        //}

        /// Static Member Constructor [Max Only One Per Class]
        /// U Can't Specify Access Modifer OR Parameter For Static Constructor
        /// Will Be Called just only one Time Per Class LifeTime Before The First Usage Of The Class
        /// the usage Of The Class As Following
        /// (1) Create Object From This Class Or From Another 
        ///     Class Inheriting From "Class"
        /// (2) Calling Static Method
        /// (3) Calling Static Property

        static Utility()
        {
            // pi = 3.14;
        }

        //public override string ToString()
        //{
        //    return $"X: {X} , Y: {Y}";
        //}

        // object Member Method --> Non Static Method
        // public double CmToInch(double cm)
        // {
        //     return cm / 2.54;
        // }
        
        // Class Member Object [static Method]
        public static double CmToInch(double cm)
        {
            return cm / 2.54;
        }

        // Object Member Method [Non Static]
        // public  double CalcCircleArea(double radius)
        // {
        //     return 3.14 * radius * radius;
        // }

        // Static Member Method
        public static double CalcCircleArea(double radius)
        {

            return PI * radius * radius;
        }

         
    }
}
