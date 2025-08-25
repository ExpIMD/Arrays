

namespace Arrays
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Hello, world!");

            int[] arr = { 1, 2, 3 };
            IMD.Arrays.Println(arr);

            int[,] mrx = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 }, { 10, 11, 12 } };

            IMD.Arrays.Println(mrx);

            Console.WriteLine();

            

            IMD.Arrays.Println(IMD.Arrays.GetSpiralMatrix(3, 4));

            int[][] jagg = new int[][] { };
            IMD.Arrays.Println(jagg);
        }
    }
}