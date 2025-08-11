using Assignment.FirstProject;
using Assignment.secondProject;
using Assignment.ThirdProject;
using Assignment.ThirdProject.Users;
using System.Drawing;

namespace Assignment
{
    internal class Program
    {

        static void ProcessDiscount(Discount discount ,decimal price ,int quentity )
        {
            if (discount != null) 
            {
               Console.WriteLine($"Type Of Discount Is: {discount.NameOfDiscount}\nDiscount Is:  {discount.CalculateDiscount(price , quentity)}");
            }
        }


        static void ProcessDiscountBasedOnUser(User user , decimal price , int quentity)
        {
            Console.WriteLine($"UserName: {user.UserName}");
            Discount? discount = user.GetDiscount(); 
            decimal NumberOfDiscount = 0;
            if(discount == null)
            {
                Console.WriteLine("Not Discount For Ths User");
                Console.WriteLine($"Total Price Is: {price * quentity}");
            }
            else
            {
                NumberOfDiscount = discount.CalculateDiscount(price, quentity);
                Console.WriteLine($"For This User , Discount Is: {NumberOfDiscount}");
                if(discount.NameOfDiscount == "PercentageDiscount")
                {
                    Console.WriteLine($"Total Price After Discount is: {price * quentity - ((price * quentity) * (NumberOfDiscount/100))}"); // 100 * 0.25
                }else if(discount.NameOfDiscount == "FlatDiscount")
                {
                    Console.WriteLine($"Total Price After Discount is: {(price * quentity) - NumberOfDiscount}");
                }
            }
        }
        static void Main(string[] args)
        {

            #region First Project

            /*
             First Project:
                1-Define 3D Point Class and the basic Constructors (use chaining in constructors).


                2-Override the ToString Function to produce this output:
                Point3D P = new Point3D (10,10,10);
                Console. WriteLine (P. ToString( ));
                Output: “Point Coordinates: (10, 10, 10)”.


                3- Read from the User the Coordinates for 2 points P1, P2 (Check the input using try Pares, Parse, Convert).

                4-Try to use ==
                If (P1 == P2)   Does it work properly? 
                5-Define an array of points and sort this array based on X & Y coordinates.
                6-Implement ICloneable interface to be able to clone the object.
                To implement more than one interface.
                class Point3D:IComparable ,ICloneable 

             
             */

              Point3D ponit3D = new Point3D(10 , 10 , 10);
              Console.WriteLine(ponit3D); //Point Coordinates: (10 , 10 , 10)
              Point3D[] ponit3Ds = new Point3D[2];
              int X , Y , Z ;
              
              
              for (int i = 0; i < 2; i++)
              {
              
                  Console.WriteLine($"--- Enter Your {i + 1} Point ---");
                  bool isParse01;
                  do
                  {
                  Console.Write("Enter X: ");
                   isParse01 = int.TryParse(Console.ReadLine() , out X);
              
                  }while (!isParse01);
              
                  do
                  {
                   Console.Write("Enter Y: ");
                   isParse01 = int.TryParse(Console.ReadLine() , out Y);
              
                  }while (!isParse01);
              
                  do
                  {
                   Console.Write("Enter Z: ");
                   isParse01 = int.TryParse(Console.ReadLine() , out Z);
              
                  }while (!isParse01);
              
                  ponit3Ds[i] = new Point3D(X , Y , Z);
              }
              
              Console.WriteLine(ponit3Ds[0]); // Point Coordinates: (10 , 10 , 10)
              Console.WriteLine(ponit3Ds[1]); // Point Coordinates: (20 , 20 , 20)
              
              if(ponit3Ds[0] == ponit3Ds[1])
              {
                  Console.WriteLine("ponit3Ds[0] == ponit3Ds[1]");
              }
              else
              {
                  Console.WriteLine("ponit3Ds[0] != ponit3Ds[1]");
              }
              
              Point3D[] ponit3Ds02 =
              {
                  new Point3D(2,3,4),
                  new Point3D(1,5,6),
                  new Point3D(2,2,4),
                  new Point3D(3,2,4),
              };
              
              Array.Sort(ponit3Ds02);
              // (1 , 5 , 6)
              // (2 , 2 , 4)
              // (2 , 3 , 4)
              // (3 , 2 , 4)
              foreach (Point3D item in ponit3Ds02)    // Point Coordinates: (1 , 5 , 6)
              {                                       // Point Coordinates: (2 , 2 , 4)
                  Console.WriteLine(item.ToString()); // Point Coordinates: (2 , 3 , 4)
              }                                       // Point Coordinates: (3 , 2 , 4)
              
              Point3D ponit3D03 = new Point3D(1,2,3);
              Point3D ponit3D04 = (Point3D)ponit3D03.Clone();
              Console.WriteLine(ponit3D03.ToString());// Point Coordinates: (1 , 2 , 3)
              Console.WriteLine(ponit3D04.ToString());// Point Coordinates: (1 , 2 , 3)

            #endregion


            #region Base Assignment session 7 Eng /Ahmed Khalid
            /*
             Second Project: 
                Define Class Maths that has four methods: Add, Subtract, Multiply, and Divide, each of them 
                takes two parameters. Call each method in Main (). 
                Modify the program so that you do not have to create an instance of class to call the four 
                methods.
             */

             Console.WriteLine(Maths.Multiply(10, 10));           // 100
             Console.WriteLine(Maths.Divide(20, 10));             // 2
             Console.WriteLine(Maths.Add(10, 10));                // 20
             Console.WriteLine(Maths.Subtract(20, 10));           // 10
             Console.WriteLine(Maths.Power(2, 5));                // 32
             Console.WriteLine(Maths.Avg([1, 2, 3, 4, 5, 6]));    // 3.5
             Console.WriteLine(Maths.operationCount);             // 6



            #endregion

            #region Third Project [Abstract Discount Class]


            #region Part 2 [Specific Discounts ]
              PercentageDiscount percentageDiscount = new PercentageDiscount(10) 
              {
                  NameOfDiscount = "percentageDiscount"
              };
              ProcessDiscount(percentageDiscount, 100, 5);
              
              FlatDiscount flatDiscount = new FlatDiscount(50) { NameOfDiscount = "FlatDiscount" }; // Type Of Discount Is: FlatDiscount
              ProcessDiscount(flatDiscount , 100 , 5);  // Discount Is:  50%
              
              BuyOneGetOneDiscount buyOneGetOneDiscount = new BuyOneGetOneDiscount() { NameOfDiscount = "BuyOneGetOneDiscount" };
              ProcessDiscount(buyOneGetOneDiscount, 100, 5); 
             #endregion//

             #region Part 3 [Discount Applicability]
              PremiumUser user01 = new PremiumUser("Ahmed zhraan");                       
              ProcessDiscountBasedOnUser(user01 , 100 , 4);                     
              Console.WriteLine("-------------------------------------");              
                                                                                             
              RegularUser user02 = new RegularUser("Mohamed Zhraan");                 
              ProcessDiscountBasedOnUser(user02, 100, 4);  // 400  -                   
                                                                                              
              Console.WriteLine("-------------------------------------");               
              GuestUser user03 = new GuestUser("Hamza Zhraan");                       
              ProcessDiscountBasedOnUser(user03, 100, 4);            
             #endregion//

             #region Part 4 [Integration]//

             /* Write a program that: 
                 o Ask  the user to input their type (Regular, Premium, or Guest). 
                 o Allows the user to input product details (price and quantity). 
                 o Calculates and displays the total discount and final price after applying the 
                 appropriate discount.
             */
             
              
              Console.WriteLine("[1]: Regular");
              Console.WriteLine("[2]: Premium");
              Console.WriteLine("[3]: Guest");
              
              bool isParse; int intputChoose; decimal price; int quentity; 
              do
              {
                Console.Write("Choose Your Type From UsersTypes: ");
                isParse = int.TryParse( Console.ReadLine(), out intputChoose);
              
              } while (!isParse);
              
              Console.Write("Enter Your Name: ");
              string name = Console.ReadLine() ?? "Not Found";
              
              
              do
              {
                  Console.Write("Enter Price Of Product: ");
                  isParse = decimal.TryParse(Console.ReadLine(), out price);
              
              } while (!isParse);
              
              do
              {
                  Console.Write("Enter Quentity Of Product: ");
                  isParse = int.TryParse(Console.ReadLine(), out quentity);
              
              } while (!isParse);
              
              if (intputChoose == 1)
              {
                  RegularUser regularUser = new RegularUser(name);
                  ProcessDiscountBasedOnUser(regularUser, price, quentity);
              }
              else if (intputChoose == 2) 
              {
                  PremiumUser premiumUser = new PremiumUser(name);
                  ProcessDiscountBasedOnUser(premiumUser, price, quentity);
              }
              else
              {
                  GuestUser guestUser = new GuestUser(name);
                  ProcessDiscountBasedOnUser(guestUser, price, quentity);
              }


            #endregion

            #endregion
        }
    }
}
