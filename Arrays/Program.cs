

namespace Arrays
{
    public class Program
    {
        public static void Main(string[] args)
        {
            int[][] arr = new int[3][] {
                new int[3] { 1, 2, 3 },
                new int[3] {4, 5, 6 },
                new int[3] {7, 8 , 1 } };

            IMD.JaggedArray.Println(IMD.JaggedArray.ImageSmooth(arr));
        }
    }
}