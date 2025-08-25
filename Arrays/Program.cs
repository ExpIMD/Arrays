

namespace Arrays
{
    public class Program
    {
        public static void Main(string[] args)
        {
            double[,] a = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
            double[] b =
            {
                1, 2, 3
            };
            Console.WriteLine(IMD.Matrix.Rank(a));
        }
    }
}