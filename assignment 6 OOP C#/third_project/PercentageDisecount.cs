using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace assignment_6_OOP_C_.third_project
{
    internal class PercentageDisecount : Discount
    {
        private decimal percentage;
        public PercentageDisecount(decimal percentage)
        {
            this.percentage = percentage;
            Name = $"{percentage}% Percentage Discount";
        }

        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return price * quantity * (percentage / 100);
        }

    }
}
