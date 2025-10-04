using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment__session2OOP
{
    internal struct Rectangle
    {
        private double width;
        private double height;
        private double Area;
        public Rectangle(double x, double y)
        {
            width = x; height = y;


        }
        public double calulate()
        {
            if (width > 0 && height > 0)
            {

                Area = width * height;
                return Area;
            }
            else {

                Console.WriteLine("error number is nagtive");
                
            }

            return-1 ;

        }
    }
}
