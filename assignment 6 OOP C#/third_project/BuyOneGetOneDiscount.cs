using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_6_OOP_C_.third_project
{
    internal class BuyOneGetOneDiscount : Discount
    {

        public BuyOneGetOneDiscount()
        {
            Name = "Buy One Get One 50% Off";
        }
        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            int eligiblePairs = quantity / 2; // every 2 items gives one half-price
            return (price / 2) * eligiblePairs;
        }
    }

}
