using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_6_OOP_C_.third_project
{
    internal class FlatDiscount : Discount
    {
        private decimal flatAmount;
        public FlatDiscount(decimal amount)
        {
            flatAmount = amount;
            Name = $"Flat Discount of {flatAmount:C}";
        }

        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return flatAmount * Math.Min(quantity, 1);
        }
    }
}
