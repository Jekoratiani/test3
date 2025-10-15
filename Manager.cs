using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopDavaleba2
{
    internal class Manager:Employee
    {
        private int teamSize;

        public int TeamSize 
        {
            get
            {
                return teamSize;
            }
            set
            {
                if (value >= 2 )
                {
                    teamSize = value;
                }
            }
        }

       




    }
}
