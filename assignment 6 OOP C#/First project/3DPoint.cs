using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_6_OOP_C_.First_project
{
    internal class _3DPoint:IComparable< _3DPoint>,ICloneable
    {
        #region prop
        public int X { get; set; }
        public int Y { get; set; }

        public int Z { get; set; }
        #endregion

        #region constractor

        public _3DPoint() : this(0,0,0) {}


        public _3DPoint(int x, int y): this(x, y, 0) {}



      public _3DPoint(int x, int y , int z)
        {
         X = x; Y = y; Z = z;  

        }

        #endregion


        #region methods

        public override string ToString()
        {
            return $" Point Coordinates: ({X},{Y},{Z})";
        }

        public int CompareTo(_3DPoint? other)
        {
            int cmp = X.CompareTo(other.X);
            if (cmp == 0) cmp = Y.CompareTo(other.Y);
            return cmp;
        }

        public object Clone()
        {
            return new _3DPoint(X, Y, Z);
        }

        public static bool operator == (_3DPoint left , _3DPoint right)
        {
            if (ReferenceEquals(left, right)) return true ;
            if (left is null || right is null) return false ;
            return left.Equals(right) ;

        }
        public static bool operator !=(_3DPoint left, _3DPoint right) => !(left == right);



        #endregion 



    }
}
