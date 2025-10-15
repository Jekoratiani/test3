using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopDavaleba2
{
    internal class Circles:Shapes
    {

        private int radius;

        public Circles(int radius)
        {
            this.radius = radius;

        }


        public int Radius 
        {
            get
            {
                return this.radius;
            }
            set
            {
                if (value > 0)
                {
                    radius = value;
                }
            }
        }






    }
}
