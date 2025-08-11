using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_6_OOP_C_.third_project
{
    internal abstract class Discount
    {
        public string Name { get; protected set; }
        public abstract decimal CalculateDiscount(decimal price, int quantity);

    }
}
