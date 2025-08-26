using System.Numerics;
using System.Text;

namespace IMD
{
    public static class JaggedArray
    {

        // CHECK METHODS
        public static bool IsNull<T>(T[][] jagg)
        {
            return jagg == null;
        }
        public static bool HasNull<T>(T[][] jagg)
        {
            if (IsNull(jagg))
                return false;

            return jagg.Any(x => x == null);
        }
        public static bool IsEmpty<T>(T[][] jagg)
        {
            return jagg.Length == 0;
        }
        public static bool IsSquare<T>(T[][] jagg)
        {
            if (IsNull(jagg))
                return false;
            if (IsEmpty(jagg))
                return false;

            int rows = jagg.Length;

            if (rows == 0)
                return false;

            for (int i = 0; i < rows; ++i)
                if (jagg[i] == null || jagg[i].Length != rows)
                    return false;

            return true;
        }
        public static bool IsFull<T>(T[][] jagg)
        {
            if (IsNull(jagg))
                return false;
            if (IsEmpty(jagg))
                return false;

            for (int i = 0; i < jagg.Length; ++i)
                if (jagg[i] == null)
                    return false;

            int expectedLength = jagg[0].Length;
            for (int i = 1; i < jagg.Length; ++i)
                if (jagg[i].Length != expectedLength)
                    return false;

            return true;
        }


        // PRINTING METHODS
        public static void Print<T>(T[][] jagg, string separator = " ")
        {
            if (IsNull(jagg))
                throw new ArgumentNullException("jagg is null");
            if (HasNull(jagg))
                throw new ArgumentNullException("jagg has null");

            if (string.IsNullOrEmpty(separator))
                throw new ArgumentNullException(nameof(separator), "separator is null or empty");

            for (int i = 0; i < jagg.Length; ++i)
            {

                for (int j = 0; j < jagg[i].Length; ++j)
                    Console.Write(jagg[i][j] + separator);

                if (i < jagg.Length - 1) // Эта проверка нужна, чтобы после крайнего эллемента зубчатого массива не было лишнего разделителя
                    Console.WriteLine();
            }
        }
        public static void Println<T>(T[][] jagg, string separator = " ")
        {
            Print(jagg, separator);
            Console.WriteLine();
        }

        // ORDERING METHODS

        public static T[] DiagonalOrderWithAlternation<T>(T[][] jagg)
        {
            if (IsNull(jagg))
                throw new ArgumentNullException("jagg is null");

            if (IsEmpty(jagg))
                return new T[0];

            int maxCols = 0;
            for (int i = 0; i < jagg.Length; ++i)
            {
                if (jagg[i] == null)
                    throw new ArgumentNullException("jagg has null");
                maxCols = Math.Max(maxCols, jagg[i].Length);
            }

            List<T> result = new List<T>();
            int row = 0, col = 0;

            while (row < jagg.Length && col < maxCols)
            {
                if (col < jagg[row].Length)
                    result.Add(jagg[row][col]);

                if ((row + col) % 2 == 0)
                {
                    if (col == maxCols - 1)
                        ++row;
                    else if (row == 0)
                        ++col;
                    else
                    {
                        --row;
                        ++col;
                    }
                }
                else
                {
                    if (row == jagg.Length - 1)
                        ++col;
                    else if (col == 0)
                        ++row;
                    else
                    {
                        ++row;
                        --col;
                    }
                }
            }
            return result.ToArray();

        }
        public static T[] DiagonalOrderBottomUp<T>(T[][] jagg)
        {
            if (IsNull(jagg))
                throw new ArgumentNullException("jagg is null");

            if (IsEmpty(jagg))
                return new T[0];

            int maxCols = 0;
            for (int i = 0; i < jagg.Length; ++i)
            {
                if (jagg[i] == null)
                    throw new ArgumentNullException("jagg has null");

                maxCols = Math.Max(maxCols, jagg[i].Length);
            }

            List<T> result = new List<T>();

            for (int d = 0; d < jagg.Length + maxCols - 1; ++d)
            {
                int row = Math.Min(d, jagg.Length - 1);
                int col = d - row;

                while (row >= 0 && col < maxCols)
                {
                    if (col < jagg[row].Length)
                        result.Add(jagg[row][col]);

                    row--;
                    col++;
                }
            }

            return result.ToArray();
        }
        public static T[] DiagonalOrderTopDown<T>(T[][] jagg)
        {
            if (IsNull(jagg))
                throw new ArgumentNullException("jagg is null");

            if (IsEmpty(jagg))
                return new T[0];

            int maxCols = 0;
            for (int i = 0; i < jagg.Length; ++i)
            {
                if (jagg[i] == null)
                    throw new ArgumentNullException("jagg has null");
                maxCols = Math.Max(maxCols, jagg[i].Length);
            }

            List<T> result = new List<T>();

            for (int d = 0; d < jagg.Length + maxCols - 1; ++d)
            {
                int col = Math.Min(d, maxCols - 1);
                int row = d - col;

                while (row < jagg.Length && col >= 0)
                {
                    if (col < jagg[row].Length)
                        result.Add(jagg[row][col]);

                    row++;
                    col--;
                }
            }

            return result.ToArray();
        }
        public static T[] GetSpiralOrder<T>(T[][] jagg)
        {
            if (IsNull(jagg))
                throw new ArgumentNullException("jagg is null");
            if (HasNull(jagg))
                throw new ArgumentNullException("jagg has null");

            if (IsEmpty(jagg))
                return new T[0];

            int totalElements = 0;
            foreach (var row in jagg) totalElements += row.Length;

            T[] result = new T[totalElements];
            int current = 0;
            int i_start = 0, j_start = 0, i_end = jagg.Length - 1, j_end = jagg[0].Length - 1;

            while (i_start <= i_end && j_start <= j_end)
            {
                for (int k = j_start; k <= j_end; ++k, ++current)
                    result[current] = jagg[i_start][k];
                ++i_start;

                for (int k = i_start; k <= i_end; ++k, ++current)
                    result[current] = jagg[k][j_end];
                --j_end;

                if (!(i_start <= i_end && j_start <= j_end)) break;

                for (int k = j_end; k >= j_start; --k, ++current)
                    result[current] = jagg[i_end][k];
                --i_end;

                for (int k = i_end; k >= i_start; --k, ++current)
                    result[current] = jagg[k][j_start];
                ++j_start;
            }
            return result;
        }

        public static void DiagonalOrderWithAlternation<T>(T[][] jagg, Action<T> A)
        {
            if (IsNull(jagg))
                throw new ArgumentNullException("jagg is null");

            if (IsEmpty(jagg))
                return;

            int maxCols = 0;
            for (int i = 0; i < jagg.Length; ++i)
            {
                if (jagg[i] == null)
                    throw new ArgumentNullException("jagg has null");
                maxCols = Math.Max(maxCols, jagg[i].Length);
            }
            int row = 0, col = 0;

            while (row < jagg.Length && col < maxCols)
            {
                if (col < jagg[row].Length)
                    A(jagg[row][col]);

                if ((row + col) % 2 == 0)
                {
                    if (col == maxCols - 1)
                        ++row;
                    else if (row == 0)
                        ++col;
                    else
                    {
                        --row;
                        ++col;
                    }
                }
                else
                {
                    if (row == jagg.Length - 1)
                        ++col;
                    else if (col == 0)
                        ++row;
                    else
                    {
                        ++row;
                        --col;
                    }
                }
            }
        }
        public static void DiagonalOrderBottomUp<T>(T[][] jagg, Action<T> A)
        {
            if (IsNull(jagg))
                throw new ArgumentNullException("jagg is null");

            if (IsEmpty(jagg))
                return;

            int maxCols = 0;
            for (int i = 0; i < jagg.Length; ++i)
            {
                if (jagg[i] == null)
                    throw new ArgumentNullException("jagg has null");

                maxCols = Math.Max(maxCols, jagg[i].Length);
            }

            for (int d = 0; d < jagg.Length + maxCols - 1; ++d)
            {
                int row = Math.Min(d, jagg.Length - 1);
                int col = d - row;

                while (row >= 0 && col < maxCols)
                {
                    if (col < jagg[row].Length)
                        A(jagg[row][col]);

                    row--;
                    col++;
                }
            }
        }
        public static void DiagonalOrderTopDown<T>(T[][] jagg, Action<T> A)
        {
            if (IsNull(jagg))
                throw new ArgumentNullException("jagg is null");

            if (IsEmpty(jagg))
                return;

            int maxCols = 0;
            for (int i = 0; i < jagg.Length; ++i)
            {
                if (jagg[i] == null)
                    throw new ArgumentNullException("jagg has null");
                maxCols = Math.Max(maxCols, jagg[i].Length);
            }

            for (int d = 0; d < jagg.Length + maxCols - 1; ++d)
            {
                int col = Math.Min(d, maxCols - 1);
                int row = d - col;

                while (row < jagg.Length && col >= 0)
                {
                    if (col < jagg[row].Length)
                        A(jagg[row][col]);

                    row++;
                    col--;
                }
            }
        }
        public static void SpiralOrder<T>(T[][] jagg, Action<T> A)
        {
            if (IsNull(jagg))
                throw new ArgumentNullException("jagg is null");
            if (HasNull(jagg))
                throw new ArgumentNullException("jagg has null");

            if (IsEmpty(jagg))
                return;

            int totalElements = 0;
            foreach (var row in jagg) totalElements += row.Length;

            int current = 0;
            int i_start = 0, j_start = 0, i_end = jagg.Length - 1, j_end = jagg[0].Length - 1;

            while (i_start <= i_end && j_start <= j_end)
            {
                for (int k = j_start; k <= j_end; ++k, ++current)
                    A(jagg[i_start][k]);
                ++i_start;

                for (int k = i_start; k <= i_end; ++k, ++current)
                    A(jagg[k][j_end]);
                --j_end;

                if (!(i_start <= i_end && j_start <= j_end)) break;

                for (int k = j_end; k >= j_start; --k, ++current)
                    A(jagg[i_end][k]);
                --i_end;

                for (int k = i_end; k >= i_start; --k, ++current)
                    A(jagg[k][j_start]);
                ++j_start;
            }
        }

        // OPERATION METHODS

        public static void SetTranspose<T>(T[][] jagg)
        {
            if (IsNull(jagg))
                throw new ArgumentNullException("jagg is null");
            if (HasNull(jagg))
                throw new ArgumentNullException("jagg has null");

            if (IsEmpty(jagg))
                return;

            if (!IsSquare(jagg))
                throw new ArgumentException("jagg isn't square");

            for (int i = 0; i < jagg.Length; ++i)
                for (int j = 0; j < jagg[i].Length / 2; ++j)
                    IMD.HelperMethods.Swap(ref jagg[i][j], ref jagg[j][i]);
        }
        public static T[][] GetTranspose<T>(T[][] jagg)
        {
            if (IsNull(jagg))
                throw new ArgumentNullException("jagg is null");
            if (HasNull(jagg))
                throw new ArgumentNullException("jagg has null");

            if (IsEmpty(jagg))
                return new T[0][];

            int rows = jagg.Length;
            int cols = jagg[0].Length;
            T[][] result = new T[cols][];

            for (int i = 0; i < cols; ++i)
            {
                result[i] = new T[rows];

                for (int j = 0; j < rows; ++j)
                    result[i][j] = jagg[j][i];
            }

            return result;
        }

        public static void SetRotate<T>(T[][] jagg)
        {
            if (IsNull(jagg))
                throw new ArgumentNullException("jagg is null");
            if (HasNull(jagg))
                throw new ArgumentNullException("jagg has null");

            if (IsEmpty(jagg))
                return;

            if (!IsSquare(jagg))
                throw new ArgumentException("jagg isn't square");

            SetTranspose(jagg);

            for (int i = 0; i < jagg.Length; ++i)
                for (int j = 0; j < jagg[i].Length / 2; ++j)
                    IMD.HelperMethods.Swap(ref jagg[i][j], ref jagg[i][jagg[i].Length - j - 1]);
        }
        public static T[][] GetRotate<T>(T[][] jagg)
        {
            if (jagg == null)
                throw new ArgumentNullException("jagg is null");
            if (jagg.Any(x => x == null))
                throw new ArgumentNullException("jagg has null");

            if (jagg.Length == 0)
                return new T[0][];

            T[][] result = GetTranspose(jagg);

            for (int i = 0; i < result.Length; ++i)
                for (int j = 0; j < result[i].Length / 2; ++j)
                    IMD.HelperMethods.Swap(ref result[i][j], ref result[i][result[i].Length - j - 1]);

            return result;
        }

        public static int[][] GetSpiralMatrix(int rows, int cols, int start = 0)
        {
            if (rows < 0)
                throw new ArgumentOutOfRangeException("rows < 0");
            if (cols < 0)
                throw new ArgumentOutOfRangeException("cols < 0");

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

                if (!(i_start <= i_end && j_start <= j_end))
                    break;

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

        public static T[][] GetReshape<T>(T[][] jagg, int rows, int cols)
        {
            if (IsNull(jagg))
                throw new ArgumentNullException("jagg is null");
            if (HasNull(jagg))
                throw new ArgumentNullException("jagg has null");

            if (rows < 0)
                throw new ArgumentOutOfRangeException("rows < 0");
            if (cols < 0)
                throw new ArgumentOutOfRangeException("cols < 0");

            // TODO

            int totalElements = 0;
            foreach (var row in jagg)
                totalElements += row.Length;

            if (totalElements != rows * cols)
                return new T[0][];

            T[][] result = new T[rows][];

            for (int i = 0; i < rows; i++)
                result[i] = new T[cols];

            int index = 0;
            for (int i = 0; i < jagg.Length; ++i)
            {
                for (int j = 0; j < jagg[i].Length; ++j)
                {
                    int row = index / cols;
                    int col = index % cols;
                    result[row][col] = jagg[i][j];
                    index++;
                }
            }
            return result;
        }
        public static T[][] GetReshape<T>(T[] array, int rows, int cols)
        {
            if (array == null)
                throw new ArgumentNullException("jagg is null");

            if (rows < 0)
                throw new ArgumentOutOfRangeException("rows < 0");
            if (cols < 0)
                throw new ArgumentOutOfRangeException("cols < 0");

            // TODO

            if (rows * cols != array.Length)
                return new T[0][];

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

        public static void SetValues(int[][] jagg, int value)
        {
            if (IsNull(jagg))
                throw new ArgumentNullException("jagg is null");

            if (IsEmpty(jagg))
                return;

            int maxCols = 0;
            for (int i = 0; i < jagg.Length; ++i)
            {
                if (jagg[i] == null)
                    throw new ArgumentNullException("jagg has null");

                maxCols = Math.Max(maxCols, jagg[i].Length);
            }

            if (maxCols == 0)
                return;

            bool firstRowHasValue = false;
            if (jagg[0].Length > 0)
            {
                for (int j = 0; j < jagg[0].Length; ++j)
                {
                    if (jagg[0][j] == value)
                    {
                        firstRowHasValue = true;
                        break;
                    }
                }
            }

            bool firstColHasValue = false;
            for (int i = 0; i < jagg.Length; ++i)
            {
                if (jagg[i].Length > 0 && jagg[i][0] == value)
                {
                    firstColHasValue = true;
                    break;
                }
            }

            for (int i = 1; i < jagg.Length; ++i)
            {
                for (int j = 1; j < jagg[i].Length; ++j)
                {
                    if (jagg[i][j] == value)
                    {
                        if (jagg[i].Length > 0)
                            jagg[i][0] = value;

                        if (j < jagg[0].Length)
                            jagg[0][j] = value;
                    }
                }
            }

            for (int i = 1; i < jagg.Length; ++i)
            {
                for (int j = 1; j < jagg[i].Length; ++j)
                {
                    bool fillRow = jagg[i].Length > 0 && jagg[i][0] == value;
                    bool fillCol = j < jagg[0].Length && jagg[0][j] == value;

                    if (fillRow || fillCol)
                        jagg[i][j] = value;
                }
            }

            if (firstRowHasValue && jagg[0].Length > 0)
                for (int j = 0; j < jagg[0].Length; ++j)
                    jagg[0][j] = value;

            if (firstColHasValue)
                for (int i = 0; i < jagg.Length; ++i)
                    if (jagg[i].Length > 0)
                        jagg[i][0] = value;
        }
        public static void SetZeroes(int[][] matrix)
        {
            SetValues(matrix, 0);
        }

        public static T[][] Multiply<T>(T[][] jagg1, T[][] jagg2)
        {
            if (IsNull(jagg1))
                throw new ArgumentNullException(nameof(jagg1));
            if (IsNull(jagg2))
                throw new ArgumentNullException(nameof(jagg2));

            if (IsEmpty(jagg1) || IsEmpty(jagg2))
                return new T[0][];

            int Rows1 = jagg1.Length;
            int Cols1 = jagg1[0].Length;
            int Rows2 = jagg2.Length;
            int Cols2 = jagg2[0].Length;

            for (int i = 0; i < jagg1.Length; ++i)
            {
                if (jagg1[i] == null)
                    throw new ArgumentException("jagg1 has null");

                if (jagg1[i].Length != Cols1)
                    throw new ArgumentException("jagg1 isn't a complete matrix");
            }

            for (int i = 0; i < jagg2.Length; ++i)
            {
                if (jagg2[i] == null)
                    throw new ArgumentException("jagg2 is null");

                if (jagg2[i].Length != Cols2)
                    throw new ArgumentException("jagg2 isn't a complete matrix");
            }

            if (Cols1 != Rows2)
                throw new ArgumentException("jagg dimensions are not compatible for multiplication");

            T[][] result = new T[Rows1][];
            for (int i = 0; i < Rows1; i++)
                result[i] = new T[Cols2];

            for (int i = 0; i < Rows1; ++i)
            {
                for (int j = 0; j < Cols2; ++j)
                {
                    dynamic sum = 0;
                    for (int k = 0; k < Cols1; ++k)
                        sum += (dynamic)jagg1[i][k] * (dynamic)jagg2[k][j];
                    result[i][j] = sum;
                }
            }

            return result;
        }
        public static double Determinant<T>(T[][] jagg)
        {
            if (IsNull(jagg))
                throw new ArgumentNullException("jagg is null");

            if (IsEmpty(jagg))
                return 0;

            for (int i = 0; i < jagg.Length; ++i)
            {
                if (jagg[i] == null)
                    throw new ArgumentNullException("jagg has null");

                if (jagg.Length != jagg[i].Length)
                    throw new ArgumentException("jagg must be square and complete");
            }

            int rows = jagg.Length;

            if (rows == 1)
                return Convert.ToDouble(jagg[0][0]);
            if (rows == 2)
                return Convert.ToDouble(jagg[0][0]) * Convert.ToDouble(jagg[1][1]) - Convert.ToDouble(jagg[0][1]) * Convert.ToDouble(jagg[1][0]);

            double result = 0;

            for (int p = 0; p < rows; ++p)
            {
                T[][] subMatrix = GetSubMatrix(jagg, 0, p);
                result += (p % 2 == 0 ? 1 : -1) * Convert.ToDouble(jagg[0][p]) * Determinant(subMatrix);
            }

            return result;
        }
        public static T[][] GetSubMatrix<T>(T[][] jagg, int excluded_row, int excluded_col)
        {
            if (IsNull(jagg))
                throw new ArgumentNullException("jagg is null");
            if (!IsSquare(jagg))
                throw new ArgumentNullException("jagg isn't square");
            if (!IsFull(jagg))
                throw new ArgumentNullException("jagg isn't full");

            if (excluded_row < 0)
                throw new ArgumentOutOfRangeException("excluded_row < 0");
            if (excluded_col < 0)
                throw new ArgumentOutOfRangeException("excluded_col < 0");
            if (excluded_row >= jagg.Length)
                throw new ArgumentException("row >= jagg.Length");
            if (excluded_col >= jagg[0].Length)
                throw new ArgumentException("col >= jagg[0].Length");

            int rows = jagg.Length;
            T[][] result = new T[rows - 1][];

            for (int i = 0; i < rows - 1; i++)
                result[i] = new T[rows - 1];

            for (int i = 0, subI = 0; i < rows; ++i)
            {
                if (i == excluded_row)
                    continue;

                for (int j = 0, subJ = 0; j < rows; ++j)
                {
                    if (j == excluded_col)
                        continue;

                    result[subI][subJ++] = jagg[i][j];
                }
                ++subI;
            }

            return result;
        }
        public static double Minor<T>(T[][] jagg, int row, int col)
        {
            if (IsNull(jagg))
                throw new ArgumentNullException("jagg is null");
            if (HasNull(jagg))
                throw new ArgumentNullException("jagg has null");

            if (IsEmpty(jagg))
                return 0;

            if (row < 0)
                throw new ArgumentOutOfRangeException("row < 0");
            if (col < 0)
                throw new ArgumentOutOfRangeException("col < 0");

            if (row >= jagg.Length)
                throw new ArgumentException("row >= jagg.Length");
            if (col >= jagg[0].Length)
                throw new ArgumentException("col >= jagg[0].Length");

            return Determinant(GetSubMatrix(jagg, row, col));
        }
        public static double Cofactor<T>(T[][] matrix, int row, int col)
        {
            return (row + col) % 2 == 0 ? Minor(matrix, row, col) : -Minor(matrix, row, col);
        }
        public static double[] SolveLinearSystem(double[][] A, double[] b)
        {
            if (IsNull(A))
                throw new ArgumentNullException("A is null");
            if (HasNull(A))
                throw new ArgumentNullException("A has null");
            if (b == null)
                throw new ArgumentNullException("b is null");

            if (IsEmpty(A))
                return new double[0];

            int rows = A.Length;

            if (rows != b.Length)
                throw new ArgumentException("Number of rows in A must match the length of b");

            double[][] augmentedMatrix = new double[rows][];

            for (int i = 0; i < rows; ++i)
            {
                augmentedMatrix[i] = new double[rows + 1];

                for (int j = 0; j < rows; ++j)
                    augmentedMatrix[i][j] = A[i][j];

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
        public static int Rank(double[][] jagg)
        {
            if (IsNull(jagg))
                throw new ArgumentNullException("jagg is null");
            if (HasNull(jagg))
                throw new ArgumentNullException("jagg has null");
            if (!IsFull(jagg))
                throw new ArgumentNullException("jagg isn't full");

            if (IsEmpty(jagg))
                return 0;

            int rows = jagg.Length;
            int cols = jagg[0].Length;
            double[][] temp = new double[rows][];

            for (int i = 0; i < rows; ++i)
                temp[i] = (double[])jagg[i].Clone();

            int result = 0;

            for (int row = 0; row < rows; ++row)
            {
                for (int col = 0; col < cols; ++col)
                {
                    if (Math.Abs(temp[row][col]) < IMD.Constants.EPSILON)
                        continue;

                    ++result;
                    double pivot = temp[row][col];

                    for (int j = col; j < cols; ++j)
                        temp[row][j] /= pivot;

                    for (int i = row + 1; i < rows; ++i)
                    {
                        double factor = temp[i][col];

                        for (int j = col; j < cols; ++j)
                            temp[i][j] -= factor * temp[row][j];
                    }
                    break;
                }
            }

            return result;
        }
        public static bool IsConsistent(double[][] A, double[] b)
        {
            if (IsNull(A))
                throw new ArgumentNullException("A is null");
            if (HasNull(A))
                throw new ArgumentNullException("A has null");
            if (b == null)
                throw new ArgumentNullException("b is null");

            if (IsEmpty(A) || b.Length == 0)
                return false;

            int rows = A.Length;
            if (rows != b.Length)
                throw new ArgumentException("Number of rows in matrix must match the length of vector b.");

            double rankA = Rank(A);
            double[][] augmentedMatrix = new double[rows][];
            for (int i = 0; i < rows; i++)
            {
                augmentedMatrix[i] = new double[rows + 1];
                for (int j = 0; j < rows; j++)
                    augmentedMatrix[i][j] = A[i][j];
                augmentedMatrix[i][rows] = b[i];
            }

            double rankAugmented = Rank(augmentedMatrix);
            return rankA == rankAugmented;
        }


        // IMAGE METHODS
        public static int[][] ImageSmooth(int[][] jagg, int kernel_size = 3)
        {
            if (jagg == null)
                throw new ArgumentNullException("jagg is null");

            if (jagg.Length == 0)
                return new int[0][];

            if (jagg.Any(x => x == null))
                throw new ArgumentNullException("jagg has null");

            if (kernel_size < 0)
                throw new ArgumentOutOfRangeException("kernel_size < 0");
            if (kernel_size % 2 == 0)
                throw new ArgumentOutOfRangeException("kernel_size % 2 == 0");

            int rows = jagg.Length;
            int cols = jagg[0].Length;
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

                            sum += jagg[ni][nj];
                            ++count;
                        }
                    }
                    result[i][j] = sum / count;
                }
            }
            return result;
        }

        // SIMULATION METHODS

        public static int[] GridIllumination(int n, int[][] lamps, int[][] queries)
        {
            if (IsNull(lamps))
                throw new ArgumentNullException("lamps is null");
            if (HasNull(lamps))
                throw new ArgumentNullException("lamps has null");
            if (!IsFull(lamps))
                throw new ArgumentNullException("lamps isn't full");

            if (IsNull(queries))
                throw new ArgumentNullException("queries is null");
            if (HasNull(queries))
                throw new ArgumentNullException("queries has null");
            if (!IsFull(queries))
                throw new ArgumentNullException("queries isn't full");

            if (IsEmpty(lamps) || IsEmpty(queries))
                return new int[0];

            var result = new List<int>();
            var lampsSet = new HashSet<(int, int)>();
            var row = new Dictionary<int, int>(); // row index
            var col = new Dictionary<int, int>(); // col index
            var diag = new Dictionary<int, int>(); // row - col
            var anti = new Dictionary<int, int>(); // row + col

            foreach (var l in lamps)
            {
                var key = (l[0], l[1]);
                if (!lampsSet.Add(key)) continue;
                row[l[0]] = row.GetValueOrDefault(l[0]) + 1;
                col[l[1]] = col.GetValueOrDefault(l[1]) + 1;
                diag[l[0] - l[1]] = diag.GetValueOrDefault(l[0] - l[1]) + 1;
                anti[l[0] + l[1]] = anti.GetValueOrDefault(l[0] + l[1]) + 1;
            }

            foreach (var q in queries)
            {
                int x = q[0], y = q[1];
                bool isIlluminated = row.ContainsKey(x) || col.ContainsKey(y) || diag.ContainsKey(x - y) || anti.ContainsKey(x + y);
                result.Add(isIlluminated ? 1 : 0);

                for (int dx = -1; dx <= 1; ++dx)
                {
                    for (int dy = -1; dy <= 1; ++dy)
                    {
                        int nx = x + dx;
                        int ny = y + dy;
                        var key = (nx, ny);
                        if (lampsSet.Remove(key))
                        {
                            --row[nx];
                            if (row[nx] == 0)
                                row.Remove(nx);

                            --col[ny];
                            if (col[ny] == 0)
                                col.Remove(ny);

                            --diag[nx - ny];
                            if (diag[nx - ny] == 0)
                                diag.Remove(nx - ny);

                            --anti[nx + ny];
                            if (anti[nx + ny] == 0)
                                anti.Remove(nx + ny);
                        }
                    }
                }
            }

            return result.ToArray();
        }

        public static int[][] FloodFill(int[][] image, int sr, int sc, int color)
        {
            if (IsNull(image))
                throw new ArgumentNullException("image is null");
            if (HasNull(image))
                throw new ArgumentNullException("image has null");
            if (!IsFull(image))
                throw new ArgumentNullException("image isn't full");

            if (sr < 0 || sr >= image.Length)
                throw new ArgumentOutOfRangeException(nameof(sr), "sr is out of bounds");
            if (sc < 0 || sc >= image[0].Length)
                throw new ArgumentOutOfRangeException(nameof(sc), "sc is out of bounds");


            int originalColor = image[sr][sc];

            if (originalColor == color)
                return image;

            int rows = image.Length;
            int cols = image[0].Length;

            Queue<(int, int)> queue = new Queue<(int, int)>();
            queue.Enqueue((sr, sc));

            while (queue.Count > 0)
            {
                var (row, col) = queue.Dequeue();
                image[row][col] = color;

                foreach (var dir in IMD.Constants.JAGGED_DIRECTIONS)
                {
                    int newRow = row + dir[0];
                    int newCol = col + dir[1];

                    if (newRow >= 0 && newRow < rows && newCol >= 0 && newCol < cols && image[newRow][newCol] == originalColor)
                        queue.Enqueue((newRow, newCol));
                }
            }

            return image;
        }

        public static int SlidingPuzzle(int[][] board)
        {
            if (IsNull(board))
                throw new ArgumentNullException("board is null");
            if (HasNull(board))
                throw new ArgumentNullException("board has null");
            if (!IsFull(board))
                throw new ArgumentNullException("board isn't full");

            int rows = board.Length;
            int cols = board[0].Length;
            int startZeroPosition = -1;
            StringBuilder startState = new StringBuilder();

            for (int i = 0; i < rows; ++i)
            {
                for (int j = 0; j < cols; ++j)
                {
                    startState.Append(board[i][j]);
                    if (board[i][j] == 0)
                        startZeroPosition = i * cols + j;
                }
            }

            StringBuilder targetState = new StringBuilder();

            for (int i = 0; i < rows * cols - 1; ++i)
                targetState.Append(i + 1);
            targetState.Append('0');

            if (startState.ToString() == targetState.ToString())
                return 0;

            Queue<(string state, int zeroPos, int moves)> queue = new Queue<(string, int, int)>();
            HashSet<string> visited = new HashSet<string>();

            queue.Enqueue((startState.ToString(), startZeroPosition, 0));
            visited.Add(startState.ToString());

            while (queue.Count > 0)
            {
                var (currentState, zeroPos, moves) = queue.Dequeue();

                int zeroRow = zeroPos / cols;
                int zeroCol = zeroPos % cols;

                foreach (var dir in IMD.Constants.JAGGED_DIRECTIONS)
                {
                    int newRow = zeroRow + dir[0];
                    int newCol = zeroCol + dir[1];

                    if (newRow >= 0 && newRow < rows && newCol >= 0 && newCol < cols)
                    {
                        int newZeroPos = newRow * cols + newCol;

                        char[] newStateChars = currentState.ToCharArray();
                        char temp = newStateChars[zeroPos];
                        newStateChars[zeroPos] = newStateChars[newZeroPos];
                        newStateChars[newZeroPos] = temp;

                        string newState = new string(newStateChars);

                        if (newState == targetState.ToString())
                            return moves + 1;

                        if (!visited.Contains(newState))
                        {
                            visited.Add(newState);
                            queue.Enqueue((newState, newZeroPos, moves + 1));
                        }
                    }
                }
            }

            return -1;
        }

        public static int[] FallBalls(int[][] grid)
        {
            if (IsNull(grid))
                throw new ArgumentNullException("grid is null");
            if (IsEmpty(grid))
                throw new ArgumentException("grid is empty");
            if (!IsFull(grid))
                throw new ArgumentException("grid isn't full");

            int N = grid.Length;
            int M = grid[0].Length;
            int[] result = new int[M];

            for (int j = 0; j < M; ++j)
            {
                int col = j;
                for (int i = 0; i < N; ++i)
                {
                    int nextCol = col + grid[i][col];

                    if (nextCol < 0 || nextCol >= M || grid[i][col] != grid[i][nextCol])
                    {
                        col = -1;
                        break;
                    }
                    col = nextCol;
                }
                result[j] = col;
            }
            return result;
        }

        // SPECIAL METHODS

        public static bool IsToeplitzMatrix<T>(T[][] jagg)
        {
            if (IsNull(jagg))
                throw new ArgumentNullException("A is null");
            if (HasNull(jagg))
                throw new ArgumentNullException("A has null");
            if (!IsFull(jagg))
                throw new ArgumentNullException("jagg isn't full");
            if (IsEmpty(jagg))
                return false;

            int rows = jagg.Length;
            int cols = jagg[0].Length;

            for (int i = 1; i < rows; ++i)
                for (int j = 1; j < cols; ++j)
                    if (!jagg[i][j].Equals(jagg[i - 1][j - 1])) return false;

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

        


        public static int CalculateMinimumHPWithoutDiagonal(int[][] dungeon)
        {
            if (IsNull(dungeon))
                throw new ArgumentNullException("dungeon is null");
            if (HasNull(dungeon))
                throw new ArgumentNullException("dungeon has null");
            if (!IsFull(dungeon))
                throw new ArgumentNullException("dungeon isn't full");

            int rows = dungeon.Length, cols = dungeon[0].Length;

            int[,] dp = new int[rows, cols];

            dp[rows - 1, cols - 1] = Math.Max(1, 1 - dungeon[rows - 1][cols - 1]);

            for (int j = cols - 2; j >= 0; --j)
                dp[rows - 1, j] = Math.Max(1, dp[rows - 1, j + 1] - dungeon[rows - 1][j]);

            for (int i = rows - 2; i >= 0; --i)
                dp[i, cols - 1] = Math.Max(1, dp[i + 1, cols - 1] - dungeon[i][cols - 1]);

            for (int i = rows - 2; i >= 0; --i)
            {
                for (int j = cols - 2; j >= 0; --j)
                {
                    int minHealth = Math.Min(dp[i + 1, j], dp[i, j + 1]);
                    dp[i, j] = Math.Max(1, minHealth - dungeon[i][j]);
                }
            }

            return dp[0, 0];
        }
        public static int CalculateMinimumHPWithDiagonal(int[][] dungeon)
        {
            if (IsNull(dungeon))
                throw new ArgumentNullException("dungeon is null");
            if (HasNull(dungeon))
                throw new ArgumentNullException("dungeon has null");
            if (!IsFull(dungeon))
                throw new ArgumentNullException("dungeon isn't full");

            int rows = dungeon.Length, cols = dungeon[0].Length;

            int[,] dp = new int[rows, cols];

            dp[rows - 1, cols - 1] = Math.Max(1, 1 - dungeon[rows - 1][cols - 1]);

            for (int j = cols - 2; j >= 0; --j)
                dp[rows - 1, j] = Math.Max(1, dp[rows - 1, j + 1] - dungeon[rows - 1][j]);

            for (int i = rows - 2; i >= 0; --i)
                dp[i, cols - 1] = Math.Max(1, dp[i + 1, cols - 1] - dungeon[i][cols - 1]);

            for (int i = rows - 2; i >= 0; --i)
            {
                for (int j = cols - 2; j >= 0; --j)
                {
                    int minHealth = Math.Min(Math.Min(dp[i + 1, j], dp[i, j + 1]), dp[i + 1, j + 1]);
                    dp[i, j] = Math.Max(1, minHealth - dungeon[i][j]);
                }
            }

            return dp[0, 0];
        }

        // TODO
        public static int LargestOverlap(int[][] image1, int[][] image2)
        {
            if (IsNull(image1))
                throw new ArgumentNullException("image1 is null");
            if (HasNull(image1))
                throw new ArgumentNullException("image1 has null");
            if (!IsFull(image1))
                throw new ArgumentNullException("image1 isn't full");

            if (IsNull(image2))
                throw new ArgumentNullException("image2 is null");
            if (HasNull(image2))
                throw new ArgumentNullException("image2 has null");
            if (!IsFull(image2))
                throw new ArgumentNullException("image2 isn't full");

            var N = image1.Length;
            var bm1 = new uint[N];
            var bm2 = new uint[N];
            var best = 0;

            for (var i = 0; i < N; ++i)
            {
                uint r1 = 0, r2 = 0;

                for (var j = 0; j < N; ++j)
                {
                    r1 |= (uint)image1[i][j] << j;
                    r2 |= (uint)image2[i][j] << j;
                }
                bm1[i] = r1;
                bm2[i] = r2;
            }

            for (var dx = -N + 1; dx < N; ++dx)
            {
                for (var dy = -N + 1; dy < N; ++dy)
                {
                    var count = 0;

                    for (var i = Math.Max(0, dx); i < N && i - dx < N; ++i)
                    {
                        var row = bm1[i];

                        if (dy > 0)
                            row <<= dy;
                        else
                            row >>= -dy;
                        count += BitOperations.PopCount(row & bm2[i - dx]);
                    }

                    if (count > best)
                        best = count;
                }
            }

            return best;
        }

        public static int MinPathCost(int[][] grid, int[][] move_cost)
        {
            if (IsNull(grid))
                throw new ArgumentNullException("grid is null");
            if (IsEmpty(grid))
                throw new ArgumentException("grid is empty");
            if (!IsFull(grid))
                throw new ArgumentException("grid isn't full");

            if (IsNull(move_cost))
                throw new ArgumentNullException("moveCost is null");
            if (IsEmpty(move_cost))
                throw new ArgumentException("moveCost is empty");
            if (!IsFull(move_cost))
                throw new ArgumentException("move_cost isn't full");

            int rows = grid.Length;
            int cols = grid[0].Length;

            for (int i = 0; i < rows; i++)
                if (grid[i].Length != cols)
                    throw new ArgumentException("All rows in grid must have the same length");
            if (move_cost.Length != grid.Max(row => row.Max()) + 1 || move_cost.Any(row => row.Length != cols))
                throw new ArgumentException("moveCost dimensions are inconsistent with grid values");

            int[] dp = new int[cols];

            for (int j = 0; j < cols; ++j)
                dp[j] = grid[0][j];

            for (int i = 1; i < rows; ++i)
            {
                int[] newDp = new int[cols];

                for (int j = 0; j < cols; ++j)
                {
                    newDp[j] = int.MaxValue;

                    for (int k = 0; k < cols; ++k)
                        newDp[j] = Math.Min(newDp[j], dp[k] + move_cost[grid[i - 1][k]][j] + grid[i][j]);
                }

                dp = newDp;
            }

            int minCost = int.MaxValue;

            for (int j = 0; j < cols; ++j)
                minCost = Math.Min(minCost, dp[j]);

            return minCost;
        }

        public static bool ContainsCicleDFS<T>(T[][] grid)
        {
            if (IsNull(grid))
                throw new ArgumentNullException("grid is null");
            if (IsEmpty(grid))
                throw new ArgumentException("grid is empty");
            if (!IsFull(grid))
                throw new ArgumentException("grid isn't full");

            int rows = grid.Length;
            int cols = grid[0].Length;
            bool[,] visited = new bool[rows, cols];

            for (int i = 0; i < rows; ++i)
                for (int j = 0; j < cols; ++j)
                    if (!visited[i, j] && DFSHelper(grid, i, j, visited))
                        return true;
            return false;

            bool DFSHelper<T>(T[][] grid, int startX, int startY, bool[,] visited)
            {
                T targetChar = grid[startX][startY];

                Stack<(int, int, int, int)> stack = new Stack<(int, int, int, int)>();
                stack.Push((startX, startY, -1, -1));
                visited[startX, startY] = true;

                while (stack.Count > 0)
                {
                    var (currentX, currentY, prevX, prevY) = stack.Pop();

                    foreach (var vector in IMD.Constants.JAGGED_DIRECTIONS)
                    {
                        int newX = currentX + vector[0];
                        int newY = currentY + vector[1];

                        if (newX == prevX && newY == prevY)
                            continue;

                        if (newX < 0 || newY < 0 || newX >= rows || newY >= cols)
                            continue;

                        if (!grid[newX][newY].Equals(targetChar))
                            continue;

                        if (visited[newX, newY])
                            return true;

                        visited[newX, newY] = true;
                        stack.Push((newX, newY, currentX, currentY));
                    }
                }

                return false;
            }
        }

        public static bool ContainsCicleBFS<T>(T[][] grid)
        {
            if (IsNull(grid))
                throw new ArgumentNullException("grid is null");
            if (IsEmpty(grid))
                throw new ArgumentException("grid is empty");
            if (!IsFull(grid))
                throw new ArgumentException("grid isn't full");

            int rows = grid.Length;
            int cols = grid[0].Length;
            bool[,] visited = new bool[rows, cols];

            for (int i = 0; i < rows; ++i)
                for (int j = 0; j < cols; ++j)
                    if (!visited[i, j] && BFSHelper(grid, i, j, visited))
                        return true;
 
            return false;

            bool BFSHelper<T>(T[][] grid, int startX, int startY, bool[,] visited)
            {
                if (visited[startX, startY]) return false;

                int N = grid.Length;
                int M = grid[0].Length;
                T targetChar = grid[startX][startY];

                Queue<(int, int, int, int)> queue = new Queue<(int, int, int, int)>();
                queue.Enqueue((startX, startY, -1, -1));
                visited[startX, startY] = true;

                while (queue.Count > 0)
                {
                    var (currentX, currentY, prevX, prevY) = queue.Dequeue();

                    foreach (var vector in IMD.Constants.JAGGED_DIRECTIONS)
                    {
                        int newX = currentX + vector[0];
                        int newY = currentY + vector[1];

                        if (newX == prevX && newY == prevY)
                            continue;
                        if (newX < 0 || newY < 0 || newX >= N || newY >= M)
                            continue;
                        if (!grid[newX][newY].Equals(targetChar))
                            continue;

                        if (visited[newX, newY]) return true;

                        visited[newX, newY] = true;
                        queue.Enqueue((newX, newY, currentX, currentY));
                    }
                }

                return false;
            }
        }

        public static int CountServers(int[][] grid)
        {
            if (grid == null || grid.Length == 0 || grid[0].Length == 0) return 0;

            int rows = grid.Length;
            int cols = grid[0].Length;
            int[] rowCount = new int[rows];
            int[] colCount = new int[cols];
            int totalServers = 0;

            // Первый проход: подсчет серверов в каждой строке и столбце
            for (int i = 0; i < rows; ++i)
            {
                for (int j = 0; j < cols; ++j)
                {
                    if (grid[i][j] == 1)
                    {
                        ++rowCount[i];
                        ++colCount[j];
                        ++totalServers;
                    }
                }
            }

            // Второй проход: подсчет изолированных серверов
            int isolated = 0;
            for (int i = 0; i < rows; ++i)
            {
                for (int j = 0; j < cols; ++j)
                {
                    if (grid[i][j] == 1 && rowCount[i] == 1 && colCount[j] == 1)
                        ++isolated;
                }
            }

            return totalServers - isolated;
        }

        public static int MovesToChessboard(int[][] board)
        {
            int n = board.Length;

            for (int i = 0; i < n; ++i)
                for (int j = 0; j < n; ++j)
                    if ((board[0][0] ^ board[i][0] ^ board[0][j] ^ board[i][j]) != 0)
                        return -1;

            int rowOnes = 0, colOnes = 0, rowSwap = 0, colSwap = 0;

            for (int i = 0; i < n; ++i)
            {
                rowOnes += board[0][i];
                colOnes += board[i][0];

                rowSwap += (board[0][i] == i % 2) ? 1 : 0;
                colSwap += (board[i][0] == i % 2) ? 1 : 0;
            }

            if (rowOnes < n / 2 || rowOnes > (n + 1) / 2) return -1;
            if (colOnes < n / 2 || colOnes > (n + 1) / 2) return -1;

            if (n % 2 == 1)
            {
                if (rowSwap % 2 != 0)
                    rowSwap = n - rowSwap;

                if (colSwap % 2 != 0)
                    colSwap = n - colSwap;
            }
            else
            {
                rowSwap = Math.Min(rowSwap, n - rowSwap);
                colSwap = Math.Min(colSwap, n - colSwap);
            }

            return (rowSwap + colSwap) / 2;
        }

        public static int ShortestPathBinaryMatrixBFS(int[][] grid)
        {
            if (IsNull(grid))
                throw new ArgumentNullException("grid is null");
            if (IsEmpty(grid))
                throw new ArgumentException("grid is empty");
            if (!IsFull(grid))
                throw new ArgumentException("grid isn't full");

            int rows = grid.Length;

            if (grid[0][0] == 1 || grid[rows - 1][rows - 1] == 1)
                return -1;

            Queue<(int, int)> queue = new Queue<(int, int)>();
            queue.Enqueue((0, 0));
            grid[0][0] = 1;

            int pathLength = 1;

            while (queue.Count > 0)
            {
                int size = queue.Count;

                for (int i = 0; i < size; ++i)
                {
                    var (x, y) = queue.Dequeue();

                    if (x == rows - 1 && y == rows  - 1)
                        return pathLength;

                    foreach (var direction in IMD.Constants.JAGGED_DIRECTIONS)
                    {
                        int newX = x + direction[0];
                        int newY = y + direction[1];

                        if (newX >= 0 && newX < rows && newY >= 0 && newY < rows && grid[newX][newY] == 0)
                        {
                            queue.Enqueue((newX, newY));
                            grid[newX][newY] = 1;
                        }
                    }
                }

                ++pathLength;
            }

            return -1;
        }

        public static bool BinaryExistI<T>(T[][] jagg, T target) where T : IComparable<T>
        {
            if (IsNull(jagg))
                throw new ArgumentNullException("jagg is null");
            if (IsEmpty(jagg))
                throw new ArgumentException("jagg is empty");
            if (!IsFull(jagg))
                throw new ArgumentException("jagg isn't full");

            int rows = jagg.Length;
            int cols = jagg[0].Length;

            if (rows == 0 || cols == 0)
                return false;

            int left = 0;
            int right = rows * cols - 1;

            while (left <= right)
            {
                int middle = left + (right - left) / 2;
                T middle_value = jagg[middle / cols][middle % cols];

                if (middle_value.Equals(target))
                    return true;
                else if (middle_value.CompareTo(target) < 0)
                    left = middle + 1;
                else
                    right = middle - 1;
            }

            return false;
        }
        public static bool BinaryExistII<T>(T[][] jagg, T target) where T : IComparable<T>
        {
            if (IsNull(jagg))
                throw new ArgumentNullException("jagg is null");
            if (IsEmpty(jagg))
                throw new ArgumentException("jagg is empty");
            if (!IsFull(jagg))
                throw new ArgumentException("jagg isn't full");

            int N = jagg.Length;
            int M = jagg[0].Length;
            int row = 0;
            int col = M - 1;

            while (row < N && col >= 0)
            {
                if (jagg[row][col].Equals(target)) return true;
                else if (jagg[row][col].CompareTo(target) < 0) --col;
                else ++row;
            }
            return false;
        }
    }
}
