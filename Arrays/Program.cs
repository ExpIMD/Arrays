

namespace Arrays
{
    public class Program
    {
        public static void Main(string[] args)
        {
            int[][] jagg1 = new int[][]
            {
                new int[]{0, 1, 3, 4},
                new int[] {5, 6 },
                new int[] {7 },
                new int[]{8, 9 },
                new int[] {10, 11, 0}
            };

            int[][] jagg2 = new int[][]
            {
                new int[]{0, 1, 2},
                new int[] {3, 4, 5 },
                new int[] {6, 7, 8 },
            };

            int[][] jagg3 = new int[][]
            {
                new int[]{0, 1, 2},
                new int[] {3, 4, 5 },
                new int[] {6, 7, 8 },
                new int[]{9, 10, 11 }
            };
            IMD.JaggedArray.Println(jagg3);

            IMD.JaggedArray.Println(IMD.JaggedArray.GetSubMatrix(jagg2, 0, 0));

            Console.WriteLine(IMD.JaggedArray.Determinant(jagg2));

            Console.WriteLine("MATRIX: ");

            int[,] mrx = new int[,] {
                {0, 1, 2},
                {3, 4, 5 },
                {6, 7, 8 },
                {9, 10, 11 }
            };

            IMD.Matrix.Println(mrx);

            IMD.Matrix.SpiralOrder(mrx, x => Console.WriteLine(x));
        }
    }
}