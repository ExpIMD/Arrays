using System;
using System.Security;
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

        public static T[] GetSpiralOrder<T>(T[,] matrix)
        {
            if (matrix == null) throw new ArgumentNullException(nameof(matrix));

            T[] result = new T[matrix.Length];
            int current = 0;
            int i_start = 0, j_start = 0, i_end = matrix.GetLength(0) - 1, j_end = matrix.GetLength(1) - 1;

            while (i_start <= i_end && j_start <= j_end)
            {
                for (int k = j_start; k <= j_end; ++k, ++current)
                    result[current] = matrix[i_start, k];
                ++i_start;

                for (int k = i_start; k <= i_end; ++k, ++current)
                    result[current] = matrix[k, j_end];
                --j_end;

                if (!(i_start <= i_end && j_start <= j_end)) break;

                for (int k = j_end; k >= j_start; --k, ++current)
                    result[current] = matrix[i_end, k];
                --i_end;

                for (int k = i_end; k >= i_start; --k, ++current)
                    result[current] = matrix[k, j_start];
                ++j_start;
            }
            return result;
        }
        public static int[,] GetSpiralMatrix(int rows, int cols, int start = 0)
        {
            if (rows < 0) throw new ArgumentOutOfRangeException(nameof(rows));
            if (cols < 0) throw new ArgumentOutOfRangeException(nameof(cols));

            int[,] result = new int[rows, cols];
            int current = start;
            int i_start = 0, j_start = 0, i_end = rows - 1, j_end = cols - 1;

            while (i_start <= i_end && j_start <= j_end)
            {
                for (int k = j_start; k <= j_end; ++k, ++current)
                    result[i_start, k] = current;
                ++i_start;

                for (int k = i_start; k <= i_end; ++k, ++current)
                    result[k, j_end] = current;
                --j_end;

                if (!(i_start <= i_end && j_start <= j_end)) break;

                for (int k = j_end; k >= j_start; --k, ++current)
                    result[i_end, k] = current;
                --i_end;

                for (int k = i_end; k >= i_start; --k, ++current)
                    result[k, j_start] = current;
                ++j_start;
            }
            return result;
        }

        public static int[,] GetSpiralSquareMatrix(int rows, int start = 0)
        {
            return GetSpiralMatrix(rows, rows, start);
        }

        public static T[][] GetReshape<T>(T[,] matrix, int rows, int cols)
        {
            if (matrix == null) throw new ArgumentNullException(nameof(matrix));
            if (rows < 0) throw new ArgumentOutOfRangeException(nameof(rows));
            if (cols < 0) throw new ArgumentOutOfRangeException(nameof(cols));

            if (matrix.Length != rows * cols) return new T[0][];

            T[][] result = new T[rows][];
            for (int i = 0; i < rows; i++)
                result[i] = new T[cols];

            for (int i = 0; i < matrix.GetLength(0); ++i)
            {
                for (int j = 0; j < matrix.GetLength(1); ++j)
                {
                    int index = i * matrix.GetLength(1) + j;
                    result[index / cols][index % cols] = matrix[i,j];
                }
            }
            return result;
        }
        public static T[,] GetReshape<T>(T[] array, int rows, int cols)
        {
            if (array == null) throw new ArgumentNullException(nameof(array));
            if (rows < 0) throw new ArgumentOutOfRangeException(nameof(rows));
            if (cols < 0) throw new ArgumentOutOfRangeException(nameof(cols));

            if (rows * cols != array.Length) return new T[0,0];
            T[,] result = new T[rows,cols];
            int current = 0;

            for (int i = 0; i < rows; ++i)
            {
                for (int j = 0; j < cols; ++j)
                    result[i,j] = array[current++];
            }

            return result;
        }

        public static int[,] ImageSmooth(int[,] matrix, int kernel_size = 3)
        {
            if (matrix == null) throw new ArgumentNullException(nameof(matrix));
            if (kernel_size < 0) throw new ArgumentOutOfRangeException(nameof(kernel_size));
            if (kernel_size % 2 == 0) throw new ArgumentOutOfRangeException(nameof(kernel_size));
            
            int rows = matrix.GetLength(0), cols = matrix.GetLength(1);
            int[,] result = new int[rows, cols];
            int radius = kernel_size / 2;

            for (int i = 0; i < rows; ++i)
            {
                for (int j = 0; j < cols; ++j)
                {
                    int sum = 0, count = 0;
                    for (int di = -radius; di <= radius; ++di)
                    {
                        for (int dj = -radius; dj <= radius; ++dj)
                        {
                            int ni = i + di, nj = j + dj;
                            if (ni < 0 || nj < 0 || nj >= cols || ni >= rows) continue;
                            sum += matrix[ni, nj];
                            ++count;
                        }
                    }
                    result[i, j] = sum / count;
                }
            }
            return result;
        }

        public static T[] DiagonalOrder<T>(T[,] matrix)
        {
            int rows = matrix.GetLength(0), cols = matrix.GetLength(1);
            T[] result = new T[rows * cols];
            int row = 0, col = 0;
            for (int i = 0; i < rows * cols; ++i)
            {
                result[i] = matrix[row, col];

                if ((row + col) % 2 == 0)
                {
                    if (col == cols - 1) ++row;
                    else if (row == 0) ++col;
                    else
                    {
                        --row;
                        ++col;
                    }
                }
                else
                {
                    if (row == rows - 1) ++col;
                    else if (col == 0) ++row;
                    else
                    {
                        ++row;
                        --col;
                    }
                }
            }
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
