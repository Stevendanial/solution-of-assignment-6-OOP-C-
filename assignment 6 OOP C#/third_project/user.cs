using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_6_OOP_C_.third_project
{
    internal abstract class user
    {
        public string Name { get; set; }
        public abstract Discount GetDiscount();
    }

    class RegularUser : user
    {
        public override Discount GetDiscount()
        {
            return new PercentageDisecount(5); // 5% discount
        }
    }


    class PremiumUser : user
    {
        public override Discount GetDiscount()
        {
            return new FlatDiscount(100); // $100 off
        }
    }

    class GuestUser : user
    {
        public override Discount GetDiscount()
        {
            return new NoDiscount();
        }
    }



}
