namespace IMD
{
    public class JaggedArray
    {
        // PRINTING METHODS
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

        public static void SetTranspose<T>(T[][] matrix)
        {
            if (matrix == null) throw new ArgumentNullException(nameof(matrix));
            if (matrix.Length != matrix[0].Length) throw new ArgumentException("Matrix isn't square");

            for (int i = 0; i < matrix.Length; ++i)
                for (int j = 0; j < matrix[i].Length / 2; ++j)
                    IMD.HelperMethods.Swap(ref matrix[i][j], ref matrix[j][i]);
        }

        public static T[][] GetTranspose<T>(T[][] matrix)
        {
            if (matrix == null) throw new ArgumentNullException(nameof(matrix));
            if (matrix.Length == 0) return new T[0][];

            int rows = matrix.Length;
            int cols = matrix[0].Length;
            T[][] result = new T[cols][];

            for (int i = 0; i < cols; ++i)
            {
                result[i] = new T[rows];
                for (int j = 0; j < rows; ++j)
                    result[i][j] = matrix[j][i];
            }

            return result;
        }

        public static void SetRotate<T>(T[][] matrix)
        {
            if (matrix == null) throw new ArgumentNullException(nameof(matrix));
            if (matrix.Length != matrix[0].Length) throw new ArgumentException("Matrix isn't square");

            SetTranspose(matrix);

            for (int i = 0; i < matrix.Length; ++i)
                for (int j = 0; j < matrix[i].Length / 2; ++j)
                    IMD.HelperMethods.Swap(ref matrix[i][j], ref matrix[i][matrix[i].Length - j - 1]);
        }

        public static T[][] GetRotate<T>(T[][] matrix)
        {
            if (matrix == null) throw new ArgumentNullException(nameof(matrix));
            if (matrix.Length == 0) return new T[0][];

            T[][] result = GetTranspose(matrix);

            for (int i = 0; i < result.Length; ++i)
                for (int j = 0; j < result[i].Length / 2; ++j)
                    IMD.HelperMethods.Swap(ref result[i][j], ref result[i][result[i].Length - j - 1]);

            return result;
        }

        public static T[] GetSpiralOrder<T>(T[][] matrix)
        {
            if (matrix == null) throw new ArgumentNullException(nameof(matrix));
            if (matrix.Length == 0) return new T[0];

            int totalElements = 0;
            foreach (var row in matrix) totalElements += row.Length;

            T[] result = new T[totalElements];
            int current = 0;
            int i_start = 0, j_start = 0, i_end = matrix.Length - 1, j_end = matrix[0].Length - 1;

            while (i_start <= i_end && j_start <= j_end)
            {
                for (int k = j_start; k <= j_end; ++k, ++current)
                    result[current] = matrix[i_start][k];
                ++i_start;

                for (int k = i_start; k <= i_end; ++k, ++current)
                    result[current] = matrix[k][j_end];
                --j_end;

                if (!(i_start <= i_end && j_start <= j_end)) break;

                for (int k = j_end; k >= j_start; --k, ++current)
                    result[current] = matrix[i_end][k];
                --i_end;

                for (int k = i_end; k >= i_start; --k, ++current)
                    result[current] = matrix[k][j_start];
                ++j_start;
            }
            return result;
        }

        public static int[][] GetSpiralMatrix(int rows, int cols, int start = 0)
        {
            if (rows < 0) throw new ArgumentOutOfRangeException(nameof(rows));
            if (cols < 0) throw new ArgumentOutOfRangeException(nameof(cols));

            int[][] result = new int[rows][];
            for (int i = 0; i < rows; i++)
                result[i] = new int[cols];

            int current = start;
            int i_start = 0, j_start = 0, i_end = rows - 1, j_end = cols - 1;

            while (i_start <= i_end && j_start <= j_end)
            {
                for (int k = j_start; k <= j_end; ++k, ++current)
                    result[i_start][k] = current;
                ++i_start;

                for (int k = i_start; k <= i_end; ++k, ++current)
                    result[k][j_end] = current;
                --j_end;

                if (!(i_start <= i_end && j_start <= j_end)) break;

                for (int k = j_end; k >= j_start; --k, ++current)
                    result[i_end][k] = current;
                --i_end;

                for (int k = i_end; k >= i_start; --k, ++current)
                    result[k][j_start] = current;
                ++j_start;
            }
            return result;
        }

        public static int[][] GetSpiralSquareMatrix(int rows, int start = 0)
        {
            return GetSpiralMatrix(rows, rows, start);
        }

        public static T[][] GetReshape<T>(T[][] matrix, int rows, int cols)
        {
            if (matrix == null) throw new ArgumentNullException(nameof(matrix));
            if (rows < 0) throw new ArgumentOutOfRangeException(nameof(rows));
            if (cols < 0) throw new ArgumentOutOfRangeException(nameof(cols));

            int totalElements = 0;
            foreach (var row in matrix) totalElements += row.Length;

            if (totalElements != rows * cols) return new T[0][];

            T[][] result = new T[rows][];
            for (int i = 0; i < rows; i++)
                result[i] = new T[cols];

            int index = 0;
            for (int i = 0; i < matrix.Length; ++i)
            {
                for (int j = 0; j < matrix[i].Length; ++j)
                {
                    int row = index / cols;
                    int col = index % cols;
                    result[row][col] = matrix[i][j];
                    index++;
                }
            }
            return result;
        }

        public static T[][] GetReshape<T>(T[] array, int rows, int cols)
        {
            if (rows < 0) throw new ArgumentOutOfRangeException(nameof(rows));
            if (cols < 0) throw new ArgumentOutOfRangeException(nameof(cols));

            if (rows * cols != array.Length) return new T[0][];

            T[][] result = new T[rows][];
            int current = 0;

            for (int i = 0; i < rows; ++i)
            {
                result[i] = new T[cols];
                for (int j = 0; j < cols; ++j)
                    result[i][j] = array[current++];
            }

            return result;
        }

        public static int[][] ImageSmooth(int[][] matrix, int kernel_size = 3)
        {
            if (matrix == null) throw new ArgumentNullException(nameof(matrix));
            if (kernel_size < 0) throw new ArgumentOutOfRangeException(nameof(kernel_size));
            if (kernel_size % 2 == 0) throw new ArgumentOutOfRangeException(nameof(kernel_size));
            if (matrix.Length == 0) return new int[0][];

            int rows = matrix.Length;
            int cols = matrix[0].Length;
            int[][] result = new int[rows][];
            for (int i = 0; i < rows; i++)
                result[i] = new int[cols];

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
                            if (ni < 0 || nj < 0 || ni >= rows || nj >= cols) continue;

                            sum += matrix[ni][nj];
                            ++count;
                        }
                    }
                    result[i][j] = sum / count;
                }
            }
            return result;
        }

        public static T[] DiagonalOrderWithAlternation<T>(T[][] matrix)
        {
            if (matrix == null) throw new ArgumentNullException(nameof(matrix));
            if (matrix.Length == 0) return new T[0];

            int rows = matrix.Length;
            int cols = matrix[0].Length;
            T[] result = new T[rows * cols];
            int row = 0, col = 0;

            for (int i = 0; i < rows * cols; ++i)
            {
                result[i] = matrix[row][col];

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

        public static T[] DiagonalOrderBottomUp<T>(T[][] matrix)
        {
            if (matrix == null) throw new ArgumentNullException(nameof(matrix));
            if (matrix.Length == 0) return new T[0];

            int rows = matrix.Length;
            int cols = matrix[0].Length;
            T[] result = new T[rows * cols];
            int index = 0;

            for (int d = 0; d < rows + cols - 1; ++d)
            {
                int row = Math.Min(d, rows - 1);
                int col = d - row;

                while (row >= 0 && col < cols)
                    result[index++] = matrix[row--][col++];
            }

            return result;
        }

        public static T[] DiagonalOrderTopDown<T>(T[][] matrix)
        {
            if (matrix == null) throw new ArgumentNullException(nameof(matrix));
            if (matrix.Length == 0) return new T[0];

            int rows = matrix.Length;
            int cols = matrix[0].Length;
            T[] result = new T[rows * cols];
            int index = 0;

            for (int d = 0; d < rows + cols - 1; ++d)
            {
                int col = Math.Min(d, cols - 1);
                int row = d - col;

                while (row < rows && col >= 0)
                    result[index++] = matrix[row++][col--];
            }

            return result;
        }

        // MATH METHODS
        public static void SetValues(int[][] matrix, int value)
        {
            if (matrix == null) throw new ArgumentNullException(nameof(matrix));
            if (matrix.Length == 0) return;

            int rows = matrix.Length;
            int cols = matrix[0].Length;
            bool firstRowHasValue = false;
            bool firstColHasValue = false;

            for (int j = 0; j < cols; ++j)
            {
                if (matrix[0][j] == value)
                {
                    firstRowHasValue = true;
                    break;
                }
            }

            for (int i = 0; i < rows; ++i)
            {
                if (matrix[i][0] == value)
                {
                    firstColHasValue = true;
                    break;
                }
            }

            for (int i = 1; i < rows; ++i)
            {
                for (int j = 1; j < cols; ++j)
                {
                    if (matrix[i][j] == value)
                    {
                        matrix[i][0] = value;
                        matrix[0][j] = value;
                    }
                }
            }

            for (int i = 1; i < rows; ++i)
                for (int j = 1; j < cols; ++j)
                    if (matrix[i][0] == value || matrix[0][j] == value)
                        matrix[i][j] = value;

            if (firstRowHasValue)
                for (int j = 0; j < cols; ++j)
                    matrix[0][j] = value;

            if (firstColHasValue)
                for (int i = 0; i < rows; i++)
                    matrix[i][0] = value;
        }

        public static void SetZeroes(int[][] matrix)
        {
            SetValues(matrix, 0);
        }

        public static T[][] Multiply<T>(T[][] matrix1, T[][] matrix2)
        {
            if (matrix1 == null) throw new ArgumentNullException(nameof(matrix1));
            if (matrix2 == null) throw new ArgumentNullException(nameof(matrix2));
            if (matrix1.Length == 0 || matrix2.Length == 0) return new T[0][];

            int aRows = matrix1.Length;
            int aCols = matrix1[0].Length;
            int bRows = matrix2.Length;
            int bCols = matrix2[0].Length;

            if (aCols != bRows) throw new ArgumentException("Matrix dimensions are not compatible for multiplication");

            T[][] result = new T[aRows][];
            for (int i = 0; i < aRows; i++)
                result[i] = new T[bCols];

            for (int i = 0; i < aRows; i++)
            {
                for (int j = 0; j < bCols; j++)
                {
                    dynamic sum = 0;
                    for (int k = 0; k < aCols; k++)
                        sum += (dynamic)matrix1[i][k] * (dynamic)matrix2[k][j];
                    result[i][j] = sum;
                }
            }

            return result;
        }

        public static double Determinant<T>(T[][] matrix)
        {
            if (matrix == null) throw new ArgumentNullException(nameof(matrix));
            if (matrix.Length == 0) return 0;
            if (matrix.Length != matrix[0].Length) throw new ArgumentException("Matrix must be square.");

            int rows = matrix.Length;

            if (rows == 1) return Convert.ToDouble(matrix[0][0]);
            if (rows == 2) return Convert.ToDouble(matrix[0][0]) * Convert.ToDouble(matrix[1][1]) - Convert.ToDouble(matrix[0][1]) * Convert.ToDouble(matrix[1][0]);

            double result = 0;

            for (int p = 0; p < rows; ++p)
            {
                T[][] subMatrix = GetSubMatrix(matrix, 0, p);
                result += (p % 2 == 0 ? 1 : -1) * Convert.ToDouble(matrix[0][p]) * Determinant(subMatrix);
            }

            return result;
        }

        public static T[][] GetSubMatrix<T>(T[][] matrix, int excluded_row, int excluded_col)
        {
            if (matrix == null) throw new ArgumentNullException(nameof(matrix));
            if (excluded_row < 0) throw new ArgumentOutOfRangeException(nameof(excluded_row));
            if (excluded_col < 0) throw new ArgumentOutOfRangeException(nameof(excluded_col));

            int rows = matrix.Length;
            T[][] result = new T[rows - 1][];
            for (int i = 0; i < rows - 1; i++)
                result[i] = new T[rows - 1];

            for (int i = 0, subI = 0; i < rows; ++i)
            {
                if (i == excluded_row) continue;
                for (int j = 0, subJ = 0; j < rows; ++j)
                {
                    if (j == excluded_col) continue;
                    result[subI][subJ++] = matrix[i][j];
                }
                subI++;
            }

            return result;
        }

        public static double Minor<T>(T[][] matrix, int row, int col)
        {
            if (row < 0) throw new ArgumentOutOfRangeException(nameof(row));
            if (col < 0) throw new ArgumentOutOfRangeException(nameof(col));

            return Determinant(GetSubMatrix(matrix, row, col));
        }

        public static double Cofactor<T>(T[][] matrix, int row, int col)
        {
            if (row < 0) throw new ArgumentOutOfRangeException(nameof(row));
            if (col < 0) throw new ArgumentOutOfRangeException(nameof(col));

            return (row + col) % 2 == 0 ? Minor(matrix, row, col) : -Minor(matrix, row, col);
        }

        public static double[] SolveLinearSystem(double[][] matrix, double[] b)
        {
            if (matrix == null) throw new ArgumentNullException(nameof(matrix));
            if (b == null) throw new ArgumentNullException(nameof(b));
            if (matrix.Length == 0) return new double[0];

            int rows = matrix.Length;
            if (rows != b.Length) throw new ArgumentException("Number of rows in matrix must match the length of vector b.");

            double[][] augmentedMatrix = new double[rows][];
            for (int i = 0; i < rows; i++)
            {
                augmentedMatrix[i] = new double[rows + 1];
                for (int j = 0; j < rows; j++)
                    augmentedMatrix[i][j] = matrix[i][j];
                augmentedMatrix[i][rows] = b[i];
            }

            for (int i = 0; i < rows; ++i)
            {
                double maxVal = Math.Abs(augmentedMatrix[i][i]);
                int maxRow = i;
                for (int k = i + 1; k < rows; ++k)
                {
                    if (Math.Abs(augmentedMatrix[k][i]) > maxVal)
                    {
                        maxVal = Math.Abs(augmentedMatrix[k][i]);
                        maxRow = k;
                    }
                }

                for (int k = i; k < rows + 1; ++k)
                {
                    double temp = augmentedMatrix[maxRow][k];
                    augmentedMatrix[maxRow][k] = augmentedMatrix[i][k];
                    augmentedMatrix[i][k] = temp;
                }

                for (int k = i + 1; k < rows; ++k)
                {
                    double factor = augmentedMatrix[k][i] / augmentedMatrix[i][i];
                    for (int j = i; j < rows + 1; ++j)
                        augmentedMatrix[k][j] -= factor * augmentedMatrix[i][j];
                }
            }

            double[] x = new double[rows];
            for (int i = rows - 1; i >= 0; --i)
            {
                x[i] = augmentedMatrix[i][rows];
                for (int j = i + 1; j < rows; ++j)
                    x[i] -= augmentedMatrix[i][j] * x[j];
                x[i] /= augmentedMatrix[i][i];
            }

            return x;
        }

        public static int Rank(double[][] matrix)
        {
            if (matrix == null) throw new ArgumentNullException(nameof(matrix));
            if (matrix.Length == 0) return 0;

            int rows = matrix.Length;
            int cols = matrix[0].Length;
            double[][] tempMatrix = new double[rows][];
            for (int i = 0; i < rows; i++)
                tempMatrix[i] = (double[])matrix[i].Clone();

            int result = 0;

            for (int row = 0; row < rows; ++row)
            {
                for (int col = 0; col < cols; ++col)
                {
                    if (Math.Abs(tempMatrix[row][col]) < IMD.Constants.EPSILON) continue;

                    ++result;
                    double pivot = tempMatrix[row][col];

                    for (int j = col; j < cols; ++j)
                        tempMatrix[row][j] /= pivot;

                    for (int i = row + 1; i < rows; ++i)
                    {
                        double factor = tempMatrix[i][col];
                        for (int j = col; j < cols; ++j)
                            tempMatrix[i][j] -= factor * tempMatrix[row][j];
                    }
                    break;
                }
            }

            return result;
        }

        public static bool IsConsistent(double[][] matrix, double[] b)
        {
            if (matrix == null) throw new ArgumentNullException(nameof(matrix));
            if (b == null) throw new ArgumentNullException(nameof(b));
            if (matrix.Length == 0) return b.Length == 0;

            int rows = matrix.Length;
            if (rows != b.Length) throw new ArgumentException("Number of rows in matrix must match the length of vector b.");

            double rankA = Rank(matrix);
            double[][] augmentedMatrix = new double[rows][];
            for (int i = 0; i < rows; i++)
            {
                augmentedMatrix[i] = new double[rows + 1];
                for (int j = 0; j < rows; j++)
                    augmentedMatrix[i][j] = matrix[i][j];
                augmentedMatrix[i][rows] = b[i];
            }

            double rankAugmented = Rank(augmentedMatrix);
            return rankA == rankAugmented;
        }

        public static bool BinaryExist<T>(T[][] matrix, T target) where T : IComparable<T>
        {
            if (matrix == null) throw new ArgumentNullException(nameof(matrix));

            int rows = matrix.Length;
            int cols = matrix[0].Length;

            if (rows == 0 || cols == 0)
                return false;

            int left = 0;
            int right = rows * cols - 1;

            while (left <= right)
            {
                int middle = left + (right - left) / 2;
                T middle_value = matrix[middle / cols][middle % cols];

                if (middle_value.Equals(target))
                    return true;
                else if (middle_value.CompareTo(target) < 0)
                    left = middle + 1;
                else
                    right = middle - 1;
            }

            return false;
        }
        public static bool IsToeplitzMatrix<T>(T[][] matrix)
        {
            if (matrix == null) throw new ArgumentNullException(nameof(matrix));

            int rows = matrix.Length;
            int cols = matrix[0].Length;

            for (int i = 1; i < rows; ++i)
                for (int j = 1; j < cols; ++j)
                    if (!matrix[i][j].Equals(matrix[i - 1][j - 1])) return false;

            return true;
        }
        public static int[][] MergeIntervals(int[][] array)
        {
            if (array == null) throw new ArgumentNullException(nameof(array));

            System.Array.Sort(array, (a, b) => a[0].CompareTo(b[0]));
            List<int[]> temp = new List<int[]>();
            int[] previous = array[0];

            for (int i = 1; i < array.Length; ++i)
            {
                if (array[i][0] <= previous[1]) previous[1] = Math.Max(previous[1], array[i][1]);
                else
                {
                    temp.Add(previous);
                    previous = array[i];
                }
            }

            temp.Add(previous);
            return temp.ToArray();
        }

        
    }
}
