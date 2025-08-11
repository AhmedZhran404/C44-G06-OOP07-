using Demo.Abstraction;
using Demo.Abstraction.Partial;
using Demo.Abstraction.Sealed;

namespace Demo
{

    internal class Program
    {
        ///static void CalcPayment(PaymentProcessor processor)
        ///{
        ///    processor.ProcessPayment(100);
        ///}


        static void Main(string[] args)
        {

            #region Abstraction

            //Rect rect = new Rect( 10,10) { Dim01 = 10 , Dim02 = 20};
            // decimal rectArea = rect.CalcArea(); // 200
            // decimal rectPeri = rect.perimeter;
            // 
            // Console.WriteLine($"Rect area = {rectArea}"); // Rect area = 200
            // Console.WriteLine($"Rect Peri = {rectPeri}"); // Rect Peri = 60


            // Square square = new Square(20);
            // 
            // decimal squareArea = square.CalcArea();
            // decimal squareperi = square.perimeter;
            // 
            // Console.WriteLine($"squareArea = {squareArea}"); // squareArea = 400
            // Console.WriteLine($"squareperi = {squareperi}"); // squareperi = 80
            // 
            // Circle circle = new Circle(10);
            // 
            // decimal circleArea = circle.CalcArea();
            // decimal circleperi = circle.perimeter;
            // Console.WriteLine($"circleArea: {circleArea}");// circleArea: 314.00
            // Console.WriteLine($"circleperi: {circleperi}");// circleperi: 62.80

            // Shape shape = new Circle(10);
            // 
            // Console.WriteLine(shape.CalcArea());
            #endregion

            #region Static Member

            // Utility utility = new Utility(1 ,2);
            // Utility utility02 = new Utility(1 ,2);

            /// The Result Of Calling This Method "CmToInch()" Will not be
            /// different by The Different Of Object State[Data(x,y)]

            // Console.WriteLine(utility.CmToInch(254)); // 100
            //Console.WriteLine(utility);
            //Console.WriteLine(utility02.CmToInch(254)); // 100

            // Object Member Function
            // Console.WriteLine(utility02.CalcCircleArea(10)); // 314 
            // Console.WriteLine(utility.CalcCircleArea(10));   // 314
            // Console.WriteLine(Utility.CalcCircleArea(10)); // 314
            // Console.WriteLine(Utility.CalcCircleArea(10)); // 314
            // 
            // Console.WriteLine(Guid.NewGuid());

            #endregion


            #region Sealed [Class , Method , Property]

            // ImmutableString str = new ImmutableString("Ahmed");
            // Console.WriteLine(str);

            #endregion


            #region Partial Class , Struct , interface , Method

            Employee employee = new Employee()
            {
                Id = 1234,
                Name = "Ahmed",
                Age = 21 , 
                Address = "Cairo"
            };

            #region Class Summary Types

            // Concrete Class
            // static Class
            // Abstract Class
            // Sealed Class
            // Partial Class

            #endregion

            #endregion


        }
    }
}
