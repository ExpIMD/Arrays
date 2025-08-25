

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

            
            IMD.Arrays.Println(IMD.Arrays.GetTranspose(mrx));

            int[][] jagg = new int[][] { };
            IMD.Arrays.Println(jagg);
        }
    }
}