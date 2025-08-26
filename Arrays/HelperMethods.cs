namespace IMD
{
    public static class HelperMethods
    {
        public static void Print<T>(T value, string separator = " ")
        {
            Console.Write(value + separator);
        }
        public static void Println<T>(T value, string separator = " ")
        {
            Console.WriteLine(value + separator);
        }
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
