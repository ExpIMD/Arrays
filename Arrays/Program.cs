

namespace Arrays
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Hello, world!");

            Console.WriteLine("ARRAY:");

            int[] arr = { 1, 2, 3, 4, 5, 6 };
            IMD.Arrays.Println(arr);

            IMD.Arrays.Println(IMD.Arrays.GetReshape(arr, 3, 2));

            Console.WriteLine("MATRIX:");

            int[,] mrx = { { 1, 2, 3, 4 }, { 4, 5, 6, 7 }, { 7, 8, 9, 10 } };

            IMD.Arrays.Println(mrx);

            Console.WriteLine();

            IMD.Arrays.Println(IMD.Arrays.GetReshape(mrx, 6, 2));

            IMD.Arrays.Println(IMD.Arrays.GetSpiralMatrix(3, 4));

            Console.WriteLine("JAGGED ARRAY:");

            int[][] jagg = new int[][] { };
            IMD.Arrays.Println(jagg);
        }
    }
}