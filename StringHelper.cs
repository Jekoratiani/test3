using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopDavaleba2
{
    internal static class StringHelper
    {
        public static void Check(string text)
        {
            if (text != "")
            {
                Console.WriteLine(text);
            }
            else
            {
                Console.WriteLine("please enter text");
            }
        }
    }
}
