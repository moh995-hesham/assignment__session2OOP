using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment__session2OOP
{
    internal struct Point
    {
        private int x; private int y;
        public void add_x_y(int X,int Y) {
        x=X;
            y=Y;
        
        }
        public int getdistance() {
            int result = 0;
            result = x - y;
            if (result > 0) {
                return result;
            }
            else
                return result * -1;
        
        
        }
    }
}
