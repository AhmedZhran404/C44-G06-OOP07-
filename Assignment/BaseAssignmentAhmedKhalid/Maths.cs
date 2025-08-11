using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.secondProject
{
    static class Maths
    {

        static public int operationCount;

        public static  double Add(double num1 , double num2)
        {
            operationCount++;
            return num1 + num2;
        } 

        public static double Subtract(double num1 , double num2)
        {
            operationCount++;
            return num1 - num2;
        } 
        public static double Multiply(double num1 , double num2)
        {
            operationCount++;
            return num1 * num2;
        } 
        public static double Divide(double num1 , double num2)
        {
            if(num2 != 0)
            {
                operationCount++;
                return num1 / num2;

            }
            return -1;
        } 


        public static double Power(double num1, double num2)
        {
            operationCount++;

            return Math.Pow(num1, num2);
        }


        public static double Avg(int[] arr) 
        {
            operationCount++;
            int sum = 0;
            foreach(int i in arr)
            {
                sum += i;
            }
            return (double) sum / arr.Length;
        }
    }
}
