using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace assignment_6_OOP_C_.third_project
{
    internal class NoDiscount :Discount
    {
        public NoDiscount()
        {
            Name = "No Discount";
        }

        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return 0;
        }

    }
}
