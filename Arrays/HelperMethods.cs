using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMD
{
    public static class HelperMethods
    {
        public static bool IsZero<T>(T value)
        {
            return Math.Abs(Convert.ToDouble(value)) < IMD.Constants.EPSILON;
        }
        public static void Swap<T>(ref T first, ref T second)
        {
            var temp = first;
            first = second;
            second = temp;
        }
    }
}
