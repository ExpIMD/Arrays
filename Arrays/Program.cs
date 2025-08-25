

namespace Arrays
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Hello, world!");

            Console.WriteLine("ARRAY:");

            int[] arr = { 1, 2, 3, 4, 5, 6 };
            IMD.Matrix.Println(arr);

            IMD.Matrix.Println(IMD.Matrix.GetReshape(arr, 3, 2));

            Console.WriteLine("MATRIX:");

            int[,] mrx = { { 1, 2, 3, 4 }, { 5, 6, 7, 8 }, { 9, 10, 11, 12 } };

            IMD.Matrix.Println(mrx);

            IMD.Matrix.Println(IMD.Matrix.DiagonalOrderTopDown(mrx));

            Console.WriteLine("JAGGED ARRAY:");

            int[][] jagg = new int[][] { };
            IMD.Matrix.Println(jagg);
        }
    }
}