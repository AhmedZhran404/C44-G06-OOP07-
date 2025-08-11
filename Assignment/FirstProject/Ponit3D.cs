using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.FirstProject
{
    internal class Point3D : IComparable , ICloneable
    {

        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }

        public Point3D(int x , int y , int z)
        {
            this.X = x;
            this.Y = y;
            this.Z = z;
        }


        public override string ToString()
        {
            
            return $"Point Coordinates: ({X} , {Y} , {Z})";
        }


        public int CompareTo(object? obj)
        {
            Point3D? ponit3D = (Point3D?)obj;

             if(ponit3D is null)
             {
               return 1;
             }

            int result = this.X.CompareTo(ponit3D.X);
            if (result != 0)
                return result;

          
            result = this.Y.CompareTo(ponit3D.Y);
            if (result != 0)
                return result;

            return 0;
        }

        public object Clone()
        {
            return new Point3D(this.X, this.Y, this.Z);
        }

        public static bool operator ==(Point3D? poit3D01, Point3D? poit3D02) 
        {
            if(poit3D01 is null && poit3D02 is not null)
            {
                return false;
            }
            else if(poit3D01 is  null && poit3D02 is not null)
            {
                return false ;
            }
            else if(poit3D01 is null && poit3D02 is not null)
            {
                return true;
            }

            if ((poit3D01.X == poit3D02.X) && (poit3D01.Y == poit3D02.Y) && (poit3D01.Z == poit3D02.Z))
            {
                return true;
            }
            
            return false ;
        }

        public static bool operator != (Point3D? poit3D01, Point3D? poit3D02) 
        {

            if (poit3D01 is null && poit3D02 is not null)
            {
                return true;
            }
            else if (poit3D01 is null && poit3D02 is not null)
            {
                return true;
            }
            else if (poit3D01 is null && poit3D02 is null)
            {
                return false;
            }

            if ((poit3D01.X == poit3D02.X) && (poit3D01.Y == poit3D02.Y) && (poit3D01.Z == poit3D02.Z))
            {
                return false;
            }

            return true;
         
        }
        
        
    }
}
