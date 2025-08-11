using assignment_6_OOP_C_.First_project;
using assignment_6_OOP_C_.second_project;
using assignment_6_OOP_C_.third_project;
using System.Transactions;

namespace assignment_6_OOP_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region first project 

            //p1

            Console.WriteLine("Enter x1 point :");
            bool t = int.TryParse(Console.ReadLine(), out int Px1);

            Console.WriteLine("Enter y1 point :");
            bool tr = int.TryParse(Console.ReadLine(), out int Py1);

            Console.WriteLine("Enter z1 point :");
            bool tre = int.TryParse(Console.ReadLine(), out int Pz1);


            //p2

            Console.WriteLine("Enter x2 point :");
            bool trr = int.TryParse(Console.ReadLine(), out int Px2);

            Console.WriteLine("Enter y2 point :");
            bool ttt = int.TryParse(Console.ReadLine(), out int Py2);

            Console.WriteLine("Enter z2 point :");
            bool ttr = int.TryParse(Console.ReadLine(), out int Pz2);




            _3DPoint P1 = new _3DPoint(Px1, Py1, Pz1);

            Console.WriteLine(P1);

            _3DPoint P2 = new _3DPoint(Px2, Py2, Pz2);

            Console.WriteLine(P2);



            Console.WriteLine($"P1 == P2? {P1 == P2}");


            _3DPoint[] p03 ={ new _3DPoint( 57, 54, 58),
                new _3DPoint( 59, 80, 60),
                new _3DPoint( 61, 25, 22),
                new _3DPoint( 89, 90, 58) };

            Array.Sort(p03);
            Console.WriteLine("Sorted Points:");
            foreach (var pt in p03)
                Console.WriteLine(pt);

            // Cloning
            _3DPoint clone = (_3DPoint)P1.Clone();
            Console.WriteLine("Cloned Point: " + clone);

            #endregion

            #region second project 

            double a = 50;
            double b = 90;

            Console.WriteLine(Maths.Add(a,b));
            Console.WriteLine(Maths.Subtract(b,a) );
            Console.WriteLine(Maths.Multiply(a,b));
            Console.WriteLine(Maths.Divide(a,b));





            #endregion


            #region third project 
            Console.Write("Enter your user type (Regular, Premium, Guest): ");
            string userType = Console.ReadLine().Trim().ToLower();

            user user;
            switch (userType)
            {
                case "regular":
                    user = new RegularUser();
                    break;
                case "premium":
                    user = new PremiumUser();
                    break;
                case "guest":
                    user = new GuestUser();
                    break;
                default:
                    Console.WriteLine("Invalid user type. Defaulting to Guest.");
                    user = new GuestUser();
                    break;
            }

            Console.Write("Enter your name: ");
            user.Name = Console.ReadLine();

            Console.Write("Enter product price: ");
            decimal price = decimal.Parse(Console.ReadLine());

            Console.Write("Enter quantity: ");
            int quantity = int.Parse(Console.ReadLine());

            Discount discount = user.GetDiscount();
            decimal discountAmount = discount.CalculateDiscount(price, quantity);
            decimal finalPrice = (price * quantity) - discountAmount;

            Console.WriteLine($"\nUser: {user.Name}");
            Console.WriteLine($"Discount Type: {discount.Name}");
            Console.WriteLine($"Original Price: {(price * quantity):C}");
            Console.WriteLine($"Discount Amount: {discountAmount:C}");
            Console.WriteLine($"Final Price: {finalPrice:C}");
        

        #endregion



    }
    }
}
