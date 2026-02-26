using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zad2_Kaigorodov
{
    internal class Companiya
    {
        public class Department
        {
            public string Name { get; set; }
            public string Reg { get; set; }
        }

        public class Employ
        {
            public string Name { get; set; }
            public string department { get; set; }
        }
    }
}
