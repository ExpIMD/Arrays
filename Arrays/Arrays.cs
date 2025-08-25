namespace IMD
{
    public class Arrays
    {
        public static void Print<T>(T[] one_dimenshion_array, string separator = " ")
        {
            if (separator == null)
                throw new ArgumentNullException(nameof(separator));

            foreach(var x in one_dimenshion_array) 
                Console.Write(x + separator);
        }
        public static void Println<T>(T[] one_dimenshion_array, string separator = " ")
        {
            Print(one_dimenshion_array, separator);
            Console.WriteLine();
        }
        public static void Print<T>(T[,] two_dimenshion_array, string separator = " ")
        {
            if (separator == null)
                throw new ArgumentNullException(nameof(separator));

            for(int i = 0; i < two_dimenshion_array.GetLength(0); ++i)
            {
                for(int j = 0; j < two_dimenshion_array.GetLength(1); ++j)
                    Console.Write(two_dimenshion_array[i, j] + separator);
                Console.WriteLine();
            }
        }
        public static void Println<T>(T[,] two_dimenshion_array, string separator = " ")
        {
            Print(two_dimenshion_array, separator);
            Console.WriteLine();
        }
    }
}
