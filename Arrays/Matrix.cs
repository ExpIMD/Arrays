using System.Numerics;
using System.Text;
using System.Linq;

namespace IMD
{
    public static class Matrix
    {
        // CHECK METHODS
        public static bool IsNull<T>(T[,] matrix)
        {
            return matrix == null;
        }
        public static bool IsEmpty<T>(T[,] matrix)
        {
            return matrix.Length == 0;
        }
        public static bool IsSquare<T>(T[,] matrix)
        {
            if (IsNull(matrix) || IsEmpty(matrix))
                return false;

            return matrix.GetLength(0) == matrix.GetLength(1);
        }

        // PRINTING METHODS
        public static void Print<T>(T[,] matrix, string separator = " ")
        {
            if (IsNull(matrix))
                throw new ArgumentNullException(nameof(matrix), "matrix is null");

            if (string.IsNullOrEmpty(separator))
                throw new ArgumentNullException(nameof(separator), "separator is null or empty");

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows; ++i)
            {
                for (int j = 0; j < cols; ++j)
                    Console.Write(matrix[i, j] + separator);

                if (i < rows - 1) // Эта проверка нужна, чтобы после крайнего эллемента зубчатого массива не было лишнего разделителя
                    Console.WriteLine();
            }
        }

        public static void Println<T>(T[,] matrix, string separator = " ")
        {
            Print(matrix, separator);
            Console.WriteLine();
        }

        // ORDERING METHODS

        public static T[] DiagonalOrderWithAlternation<T>(T[,] matrix)
        {
            if (IsNull(matrix))
                throw new ArgumentNullException("matrix is null");

            if (IsEmpty(matrix))
                return new T[0];

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            List<T> result = new List<T>();
            int row = 0, col = 0;

            while (row < rows && col < cols)
            {
                result.Add(matrix[row, col]);

                if ((row + col) % 2 == 0)
                {
                    if (col == cols - 1)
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
                    if (row == rows - 1)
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
        public static T[] DiagonalOrderBottomUp<T>(T[,] matrix)
        {
            if (IsNull(matrix))
                throw new ArgumentNullException("matrix is null");

            if (IsEmpty(matrix))
                return new T[0];

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            List<T> result = new List<T>();

            for (int d = 0; d < rows + cols - 1; ++d)
            {
                int row = Math.Min(d, rows - 1);
                int col = d - row;

                while (row >= 0 && col < cols)
                {
                    if (col < cols)
                        result.Add(matrix[row, col]);

                    row--;
                    col++;
                }
            }

            return result.ToArray();
        }
        public static T[] DiagonalOrderTopDown<T>(T[,] matrix)
        {
            if (IsNull(matrix))
                throw new ArgumentNullException("matrix is null");

            if (IsEmpty(matrix))
                return new T[0];

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            List<T> result = new List<T>();

            for (int d = 0; d < rows + cols - 1; ++d)
            {
                int col = Math.Min(d, cols - 1);
                int row = d - col;

                while (row < rows && col >= 0)
                {
                    if (col < cols)
                        result.Add(matrix[row, col]);

                    row++;
                    col--;
                }
            }

            return result.ToArray();
        }
        public static T[] GetSpiralOrder<T>(T[,] matrix)
        {
            if (IsNull(matrix))
                throw new ArgumentNullException("matrix is null");

            if (IsEmpty(matrix))
                return new T[0];

            int totalElements = matrix.Length;
            T[] result = new T[totalElements];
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

        public static void DiagonalOrderWithAlternation<T>(T[,] matrix, Action<T> A)
        {
            if (IsNull(matrix))
                throw new ArgumentNullException("matrix is null");

            if (IsEmpty(matrix))
                return;

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int row = 0, col = 0;

            while (row < rows && col < cols)
            {
                A(matrix[row, col]);

                if ((row + col) % 2 == 0)
                {
                    if (col == cols - 1)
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
                    if (row == rows - 1)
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
        public static void DiagonalOrderBottomUp<T>(T[,] matrix, Action<T> A)
        {
            if (IsNull(matrix))
                throw new ArgumentNullException("matrix is null");

            if (IsEmpty(matrix))
                return;

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int d = 0; d < rows + cols - 1; ++d)
            {
                int row = Math.Min(d, rows - 1);
                int col = d - row;

                while (row >= 0 && col < cols)
                {
                    if (col < cols)
                        A(matrix[row, col]);

                    row--;
                    col++;
                }
            }
        }
        public static void DiagonalOrderTopDown<T>(T[,] matrix, Action<T> A)
        {
            if (IsNull(matrix))
                throw new ArgumentNullException("matrix is null");

            if (IsEmpty(matrix))
                return;

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int d = 0; d < rows + cols - 1; ++d)
            {
                int col = Math.Min(d, cols - 1);
                int row = d - col;

                while (row < rows && col >= 0)
                {
                    if (col < cols)
                        A(matrix[row, col]);

                    row++;
                    col--;
                }
            }
        }
        public static void SpiralOrder<T>(T[,] matrix, Action<T> A)
        {
            if (IsNull(matrix))
                throw new ArgumentNullException("matrix is null");

            if (IsEmpty(matrix))
                return;

            int totalElements = matrix.Length;
            int current = 0;
            int i_start = 0, j_start = 0, i_end = matrix.GetLength(0) - 1, j_end = matrix.GetLength(1) - 1;

            while (i_start <= i_end && j_start <= j_end)
            {
                for (int k = j_start; k <= j_end; ++k, ++current)
                    A(matrix[i_start, k]);
                ++i_start;

                for (int k = i_start; k <= i_end; ++k, ++current)
                    A(matrix[k, j_end]);
                --j_end;

                if (!(i_start <= i_end && j_start <= j_end)) break;

                for (int k = j_end; k >= j_start; --k, ++current)
                    A(matrix[i_end, k]);
                --i_end;

                for (int k = i_end; k >= i_start; --k, ++current)
                    A(matrix[k, j_start]);
                ++j_start;
            }
        }

        // OPERATION METHODS

        public static void SetTranspose<T>(T[,] matrix)
        {
            if (IsNull(matrix))
                throw new ArgumentNullException("matrix is null");
            if (!IsSquare(matrix))
                throw new ArgumentException("matrix isn't square");

            int n = matrix.GetLength(0);
            for (int i = 0; i < n; ++i)
                for (int j = i + 1; j < n; ++j)
                    IMD.HelperMethods.Swap(ref matrix[i, j], ref matrix[j, i]);
        }
        public static T[,] GetTranspose<T>(T[,] matrix)
        {
            if (IsNull(matrix))
                throw new ArgumentNullException("matrix is null");

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            T[,] result = new T[cols, rows];

            for (int i = 0; i < rows; ++i)
                for (int j = 0; j < cols; ++j)
                    result[j, i] = matrix[i, j];

            return result;
        }

        public static void SetRotate<T>(T[,] matrix)
        {
            if (IsNull(matrix))
                throw new ArgumentNullException("matrix is null");
            if (!IsSquare(matrix))
                throw new ArgumentException("matrix isn't square");

            SetTranspose(matrix);
            int n = matrix.GetLength(0);
            for (int i = 0; i < n; ++i)
                for (int j = 0; j < n / 2; ++j)
                    IMD.HelperMethods.Swap(ref matrix[i, j], ref matrix[i, n - j - 1]);
        }
        public static T[,] GetRotate<T>(T[,] matrix)
        {
            if (IsNull(matrix))
                throw new ArgumentNullException("matrix is null");

            T[,] result = GetTranspose(matrix);
            int n = result.GetLength(0);
            for (int i = 0; i < n; ++i)
                for (int j = 0; j < n / 2; ++j)
                    IMD.HelperMethods.Swap(ref result[i, j], ref result[i, n - j - 1]);

            return result;
        }

        public static int[,] GetSpiralMatrix(int rows, int cols, int start = 0)
        {
            if (rows < 0)
                throw new ArgumentOutOfRangeException("rows < 0");
            if (cols < 0)
                throw new ArgumentOutOfRangeException("cols < 0");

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

                if (!(i_start <= i_end && j_start <= j_end))
                    break;

                for (int k = j_end; k >= j_start; --k, ++current)
                    result[i_end, k] = current;
                --i_end;

                for (int k = i_end; k >= i_start; --k, ++current)
                    result[k, j_start] = current;
                ++j_start;
            }
            return result;
        }
        public static int[,] GetSpiralSquareMatrix(int size, int start = 0)
        {
            return GetSpiralMatrix(size, size, start);
        }

        public static T[,] GetReshape<T>(T[,] matrix, int rows, int cols)
        {
            if (IsNull(matrix))
                throw new ArgumentNullException("matrix is null");

            int totalElements = matrix.Length;
            if (rows < 0 || cols < 0 || totalElements != rows * cols)
                throw new ArgumentOutOfRangeException("Invalid dimensions for reshaping");

            T[,] result = new T[rows, cols];
            int index = 0;

            for (int i = 0; i < matrix.GetLength(0); ++i)
                for (int j = 0; j < matrix.GetLength(1); ++j)
                {
                    int row = index / cols;
                    int col = index % cols;
                    result[row, col] = matrix[i, j];
                    index++;
                }

            return result;
        }

        public static void SetValues<T>(T[,] matrix, T value)
        {
            if (IsNull(matrix))
                throw new ArgumentNullException("matrix is null");

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            if (rows == 0 || cols == 0)
                return;

            bool firstRowHasValue = false;
            for (int j = 0; j < cols; ++j)
            {
                if (matrix[0, j].Equals(value))
                {
                    firstRowHasValue = true;
                    break;
                }
            }

            bool firstColHasValue = false;
            for (int i = 0; i < rows; ++i)
            {
                if (matrix[i, 0].Equals(value))
                {
                    firstColHasValue = true;
                    break;
                }
            }

            for (int i = 1; i < rows; ++i)
                for (int j = 1; j < cols; ++j)
                    if (matrix[i, j].Equals(value))
                    {
                        matrix[i, 0] = value;
                        matrix[0, j] = value;
                    }

            for (int i = 1; i < rows; ++i)
                for (int j = 1; j < cols; ++j)
                    if (matrix[i, 0].Equals(value) || matrix[0, j].Equals(value))
                        matrix[i, j] = value;

            if (firstRowHasValue)
                for (int j = 0; j < cols; ++j)
                    matrix[0, j] = value;

            if (firstColHasValue)
                for (int i = 0; i < rows; ++i)
                    matrix[i, 0] = value;
        }
        public static void SetZeroes<T>(T[,] matrix)
        {
            SetValues(matrix, default(T));
        }

        public static T[,] Multiply<T>(T[,] matrix1, T[,] matrix2)
        {
            if (IsNull(matrix1))
                throw new ArgumentNullException(nameof(matrix1));
            if (IsNull(matrix2))
                throw new ArgumentNullException(nameof(matrix2));

            if (IsEmpty(matrix1) || IsEmpty(matrix2))
                return new T[0, 0];

            int rows1 = matrix1.GetLength(0);
            int cols1 = matrix1.GetLength(1);
            int rows2 = matrix2.GetLength(0);
            int cols2 = matrix2.GetLength(1);

            if (cols1 != rows2)
                throw new ArgumentException("Matrix dimensions are not compatible for multiplication");

            T[,] result = new T[rows1, cols2];

            for (int i = 0; i < rows1; ++i)
            {
                for (int j = 0; j < cols2; ++j)
                {
                    dynamic sum = 0;
                    for (int k = 0; k < cols1; ++k)
                        sum += (dynamic)matrix1[i, k] * (dynamic)matrix2[k, j];
                    result[i, j] = sum;
                }
            }

            return result;
        }

        public static double Determinant<T>(T[,] matrix)
        {
            if (IsNull(matrix))
                throw new ArgumentNullException("matrix is null");

            if (IsEmpty(matrix))
                return 0;

            if (!IsSquare(matrix))
                throw new ArgumentException("matrix must be square");

            int n = matrix.GetLength(0);

            if (n == 1)
                return Convert.ToDouble(matrix[0, 0]);
            if (n == 2)
                return Convert.ToDouble(matrix[0, 0]) * Convert.ToDouble(matrix[1, 1]) -
                       Convert.ToDouble(matrix[0, 1]) * Convert.ToDouble(matrix[1, 0]);

            double result = 0;

            for (int p = 0; p < n; ++p)
            {
                T[,] subMatrix = GetSubMatrix(matrix, 0, p);
                result += (p % 2 == 0 ? 1 : -1) * Convert.ToDouble(matrix[0, p]) * Determinant(subMatrix);
            }

            return result;
        }

        public static T[,] GetSubMatrix<T>(T[,] matrix, int excludedRow, int excludedCol)
        {
            if (IsNull(matrix))
                throw new ArgumentNullException("matrix is null");
            if (!IsSquare(matrix))
                throw new ArgumentException("matrix isn't square");

            int n = matrix.GetLength(0);
            if (excludedRow < 0 || excludedRow >= n)
                throw new ArgumentOutOfRangeException("excludedRow out of range");
            if (excludedCol < 0 || excludedCol >= n)
                throw new ArgumentOutOfRangeException("excludedCol out of range");

            T[,] result = new T[n - 1, n - 1];

            for (int i = 0, subI = 0; i < n; ++i)
            {
                if (i == excludedRow)
                    continue;

                for (int j = 0, subJ = 0; j < n; ++j)
                {
                    if (j == excludedCol)
                        continue;

                    result[subI, subJ++] = matrix[i, j];
                }
                ++subI;
            }

            return result;
        }

        public static double Minor<T>(T[,] matrix, int row, int col)
        {
            if (IsNull(matrix))
                throw new ArgumentNullException("matrix is null");

            if (IsEmpty(matrix))
                return 0;

            int n = matrix.GetLength(0);
            if (row < 0 || row >= n)
                throw new ArgumentOutOfRangeException("row out of range");
            if (col < 0 || col >= n)
                throw new ArgumentOutOfRangeException("col out of range");

            return Determinant(GetSubMatrix(matrix, row, col));
        }

        public static double Cofactor<T>(T[,] matrix, int row, int col)
        {
            return (row + col) % 2 == 0 ? Minor(matrix, row, col) : -Minor(matrix, row, col);
        }

        public static double[] SolveLinearSystem(double[,] A, double[] b)
        {
            if (IsNull(A))
                throw new ArgumentNullException("A is null");
            if (b == null)
                throw new ArgumentNullException("b is null");

            if (IsEmpty(A))
                return new double[0];

            int rows = A.GetLength(0);
            int cols = A.GetLength(1);

            if (rows != b.Length)
                throw new ArgumentException("Number of rows in A must match the length of b");

            double[,] augmentedMatrix = new double[rows, cols + 1];

            for (int i = 0; i < rows; ++i)
            {
                for (int j = 0; j < cols; ++j)
                    augmentedMatrix[i, j] = A[i, j];

                augmentedMatrix[i, cols] = b[i];
            }

            for (int i = 0; i < rows; ++i)
            {
                double maxVal = Math.Abs(augmentedMatrix[i, i]);
                int maxRow = i;

                for (int k = i + 1; k < rows; ++k)
                {
                    if (Math.Abs(augmentedMatrix[k, i]) > maxVal)
                    {
                        maxVal = Math.Abs(augmentedMatrix[k, i]);
                        maxRow = k;
                    }
                }

                for (int k = i; k < cols + 1; ++k)
                {
                    double temp = augmentedMatrix[maxRow, k];

                    augmentedMatrix[maxRow, k] = augmentedMatrix[i, k];
                    augmentedMatrix[i, k] = temp;
                }

                for (int k = i + 1; k < rows; ++k)
                {
                    double factor = augmentedMatrix[k, i] / augmentedMatrix[i, i];

                    for (int j = i; j < cols + 1; ++j)
                        augmentedMatrix[k, j] -= factor * augmentedMatrix[i, j];
                }
            }

            double[] x = new double[rows];

            for (int i = rows - 1; i >= 0; --i)
            {
                x[i] = augmentedMatrix[i, cols];
                for (int j = i + 1; j < cols; ++j)
                    x[i] -= augmentedMatrix[i, j] * x[j];
                x[i] /= augmentedMatrix[i, i];
            }

            return x;
        }

        public static int Rank(double[,] matrix)
        {
            if (IsNull(matrix))
                throw new ArgumentNullException("matrix is null");

            if (IsEmpty(matrix))
                return 0;

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            double[,] temp = (double[,])matrix.Clone();

            int rank = 0;

            for (int row = 0; row < rows; ++row)
            {
                for (int col = 0; col < cols; ++col)
                {
                    if (Math.Abs(temp[row, col]) < IMD.Constants.EPSILON)
                        continue;

                    ++rank;
                    double pivot = temp[row, col];

                    for (int j = col; j < cols; ++j)
                        temp[row, j] /= pivot;

                    for (int i = row + 1; i < rows; ++i)
                    {
                        double factor = temp[i, col];
                        for (int j = col; j < cols; ++j)
                            temp[i, j] -= factor * temp[row, j];
                    }
                    break;
                }
            }

            return rank;
        }

        public static bool IsConsistent(double[,] A, double[] b)
        {
            // TODO
            return false;
        }



    }
}

