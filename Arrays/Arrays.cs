using System.Security.Cryptography;

namespace IMD
{
    public class Arrays
    {
        // PRINTING METHODS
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
        public static void Print<T>(T[,] matrix, string separator = " ")
        {
            if (separator == null)
                throw new ArgumentNullException(nameof(separator));

            for(int i = 0; i < matrix.GetLength(0); ++i)
            {
                for(int j = 0; j < matrix.GetLength(1); ++j)
                    Console.Write(matrix[i, j] + separator);
                if (i < matrix.GetLength(0) - 1) Console.WriteLine();
            }
        }
        public static void Println<T>(T[,] two_dimenshion_array, string separator = " ")
        {
            Print(two_dimenshion_array, separator);
            Console.WriteLine();
        }
        public static void Print<T>(T[][] jagged_array, string separator = " ")
        {
            if (separator == null)
                throw new ArgumentNullException(nameof(separator));

            for (int i = 0; i < jagged_array.Length; ++i)
            {
                for (int j = 0; j < jagged_array[i].Length; ++j)
                    Console.Write(jagged_array[i][j] + separator);
                if (i < jagged_array.Length - 1) Console.WriteLine();
            }
        }
        public static void Println<T>(T[][] jagged_array, string separator = " ")
        {
            Print(jagged_array, separator);
            Console.WriteLine();
        }

        // TRANSPOSE AND ROTATE METHODS

        public static void SetTranspose<T>(T[,] matrix)
        {
            if (matrix == null) throw new ArgumentNullException(nameof(matrix));
            if (matrix.GetLength(0) != matrix.GetLength(1)) throw new ArgumentException("Matrix isn't square");

            for (int i = 0; i < matrix.GetLength(0); ++i)
                for (int j = 0; j < matrix.GetLength(1) / 2; ++j)
                    Swap(ref matrix[i, j], ref matrix[j, i]);
        }
        public static T[,] GetTranspose<T>(T[,] matrix)
        {
            if (matrix == null) throw new ArgumentNullException(nameof(matrix));

            T[,] result = new T[matrix.GetLength(1), matrix.GetLength(0)];

            for (int i = 0; i < matrix.GetLength(0); ++i)
                for (int j = 0; j < matrix.GetLength(1); ++j)
                    result[j, i] = matrix[i, j];

            return result;
        }

        public static void SetRotate<T>(T[,] matrix)
        {
            if (matrix == null) throw new ArgumentNullException(nameof(matrix));
            if (matrix.GetLength(0) != matrix.GetLength(1)) throw new ArgumentException("Matrix isn't square");

            SetTranspose(matrix);

            for (int i = 0; i < matrix.GetLength(0); ++i)
                for (int j = 0; j < matrix.GetLength(1) / 2; ++j)
                    Swap(ref matrix[i, j], ref matrix[i, matrix.GetLength(1) - j - 1]);
        }

        public static T[,] GetRotate<T>(T[,] matrix)
        {
            if (matrix == null) throw new ArgumentNullException(nameof(matrix));

            T[,] result = GetTranspose(matrix);

            for (int i = 0; i < result.GetLength(0); ++i)
                for (int j = 0; j < result.GetLength(1) / 2; ++j)
                    Swap(ref result[i, j], ref result[i, result.GetLength(1) - j - 1]);

            return result;
        }

        public static void Swap<T>(ref T first, ref T second)
        {
            var temp = first;
            first = second;
            second = temp;
        }
    }
}
