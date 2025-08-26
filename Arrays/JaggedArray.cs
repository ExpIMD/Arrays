using System.Text;
using System.Numerics;

namespace IMD
{
    public static class JaggedArray
    {
        public static readonly int[][] directions = new int[][] {
            new[] { 0, 1 },
            new[] { 1, 0 },
            new[] { 0, -1 },
            new[] { -1, 0 }};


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

        public static bool BinaryExistI<T>(T[][] matrix, T target) where T : IComparable<T>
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

        public static int[] GridIllumination(int n, int[][] lamps, int[][] queries)
        {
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
                bool isIlluminated = row.ContainsKey(x) ||
                                     col.ContainsKey(y) ||
                                     diag.ContainsKey(x - y) ||
                                     anti.ContainsKey(x + y);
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
                            if (row[nx] == 0) row.Remove(nx);

                            --col[ny];
                            if (col[ny] == 0) col.Remove(ny);

                            --diag[nx - ny];
                            if (diag[nx - ny] == 0) diag.Remove(nx - ny);

                            --anti[nx + ny];
                            if (anti[nx + ny] == 0) anti.Remove(nx + ny);
                        }
                    }
                }
            }
            return result.ToArray();
        }

        public static int[][] FloodFill(int[][] image, int sr, int sc, int color)
        {
            int originalColor = image[sr][sc];

            if (originalColor == color)
                return image;

            int rows = image.Length;
            int cols = image[0].Length;

            Queue<(int, int)> queue = new Queue<(int, int)>();
            queue.Enqueue((sr, sc));

            int[][] directions = new int[][] {
            new int[] {-1, 0}, // Up
            new int[] {1, 0},  // Down
            new int[] {0, -1}, // Left
            new int[] {0, 1}   // Right
        };

            while (queue.Count > 0)
            {
                var (row, col) = queue.Dequeue();
                image[row][col] = color;

                foreach (var dir in directions)
                {
                    int newRow = row + dir[0];
                    int newCol = col + dir[1];

                    if (newRow >= 0 && newRow < rows && newCol >= 0 && newCol < cols && image[newRow][newCol] == originalColor)
                        queue.Enqueue((newRow, newCol));
                }
            }

            return image;
        }

        
        public static bool BinaryExistII<T>(T[][] matrix, T target) where T : IComparable<T>
        {
            int N = matrix.Length;
            int M = matrix[0].Length;
            int row = 0;
            int col = M - 1;

            while (row < N && col >= 0)
            {
                if (matrix[row][col].Equals(target)) return true;
                else if (matrix[row][col].CompareTo(target) < 0) --col;
                else ++row;
            }
            return false;
        }

        public static int SlidingPuzzle(int[][] board)
        {
            int rows = board.Length;
            int cols = board[0].Length;

            int startZeroPos = -1;
            StringBuilder startState = new StringBuilder();
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    startState.Append(board[i][j]);
                    if (board[i][j] == 0)
                    {
                        startZeroPos = i * cols + j;
                    }
                }
            }

            StringBuilder targetState = new StringBuilder();
            for (int i = 0; i < rows * cols - 1; i++)
                targetState.Append(i + 1);
            targetState.Append('0');

            if (startState.ToString() == targetState.ToString())
                return 0;

            Queue<(string state, int zeroPos, int moves)> queue = new Queue<(string, int, int)>();
            HashSet<string> visited = new HashSet<string>();

            queue.Enqueue((startState.ToString(), startZeroPos, 0));
            visited.Add(startState.ToString());

            while (queue.Count > 0)
            {
                var (currentState, zeroPos, moves) = queue.Dequeue();

                int zeroRow = zeroPos / cols;
                int zeroCol = zeroPos % cols;

                foreach (var dir in directions)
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

        public static int ContainVirus(int[][] isInfected)
        {
            int m = isInfected.Length, n = isInfected[0].Length, totalWalls = 0;

            while (true)
            {
                List<HashSet<int>> regions = new();
                List<HashSet<int>> threats = new();
                List<int> wallsNeeded = new();
                bool[] visited = new bool[m * n];

                for (int i = 0; i < m; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (isInfected[i][j] == 1 && !visited[i * n + j])
                        {
                            HashSet<int> region = new(), threat = new();
                            int walls = 0;
                            DFS(isInfected, visited, i, j, n, region, threat, ref walls);
                            regions.Add(region);
                            threats.Add(threat);
                            wallsNeeded.Add(walls);
                        }
                    }
                }

                if (regions.Count == 0) break;

                int maxThreatIndex = 0;
                for (int i = 1; i < threats.Count; i++)
                {
                    if (threats[i].Count > threats[maxThreatIndex].Count)
                        maxThreatIndex = i;
                }

                totalWalls += wallsNeeded[maxThreatIndex];

                foreach (int cell in regions[maxThreatIndex])
                    isInfected[cell / n][cell % n] = -1;

                for (int i = 0; i < regions.Count; i++)
                {
                    if (i != maxThreatIndex)
                        foreach (int cell in threats[i])
                            isInfected[cell / n][cell % n] = 1;
                }
            }

            return totalWalls;

            void DFS(int[][] isInfected, bool[] visited, int i, int j, int n, HashSet<int> region, HashSet<int> threat, ref int walls)
            {
                int m = isInfected.Length;
                Stack<int> stack = new();
                stack.Push(i * n + j);

                while (stack.Count > 0)
                {
                    int cell = stack.Pop();
                    i = cell / n;
                    j = cell % n;
                    if (visited[cell]) continue;
                    visited[cell] = true;
                    region.Add(cell);

                    foreach (var dir in directions)
                    {
                        int ni = i + dir[0], nj = j + dir[1], nextCell = ni * n + nj;
                        if (ni >= 0 && ni < m && nj >= 0 && nj < n)
                        {
                            if (isInfected[ni][nj] == 0)
                            {
                                threat.Add(nextCell);
                                walls++;
                            }
                            else if (isInfected[ni][nj] == 1 && !visited[nextCell])
                            {
                                stack.Push(nextCell);
                            }
                        }
                    }
                }
            }
        }
        public static int CalculateMinimumHPWithoutDiagonal(int[][] dungeon)
        {
            int m = dungeon.Length;
            int n = dungeon[0].Length;

            int[,] dp = new int[m, n];

            dp[m - 1, n - 1] = Math.Max(1, 1 - dungeon[m - 1][n - 1]);

            for (int j = n - 2; j >= 0; --j)
                dp[m - 1, j] = Math.Max(1, dp[m - 1, j + 1] - dungeon[m - 1][j]);

            for (int i = m - 2; i >= 0; --i)
                dp[i, n - 1] = Math.Max(1, dp[i + 1, n - 1] - dungeon[i][n - 1]);

            for (int i = m - 2; i >= 0; --i)
            {
                for (int j = n - 2; j >= 0; --j)
                {
                    int minHealth = Math.Min(dp[i + 1, j], dp[i, j + 1]);
                    dp[i, j] = Math.Max(1, minHealth - dungeon[i][j]);
                }
            }

            return dp[0, 0];
        }
        public static int CalculateMinimumHPWithDiagonal(int[][] dungeon)
        {
            int m = dungeon.Length;
            int n = dungeon[0].Length;

            int[,] dp = new int[m, n];

            dp[m - 1, n - 1] = Math.Max(1, 1 - dungeon[m - 1][n - 1]);

            for (int j = n - 2; j >= 0; --j)
                dp[m - 1, j] = Math.Max(1, dp[m - 1, j + 1] - dungeon[m - 1][j]);

            for (int i = m - 2; i >= 0; --i)
                dp[i, n - 1] = Math.Max(1, dp[i + 1, n - 1] - dungeon[i][n - 1]);

            for (int i = m - 2; i >= 0; --i)
            {
                for (int j = n - 2; j >= 0; --j)
                {
                    int minHealth = Math.Min(Math.Min(dp[i + 1, j], dp[i, j + 1]), dp[i + 1, j + 1]);
                    dp[i, j] = Math.Max(1, minHealth - dungeon[i][j]);
                }
            }

            return dp[0, 0];
        }

        public static int LargestOverlap(int[][] img1, int[][] img2)
        {
            var N = img1.Length;
            var bm1 = new uint[N];
            var bm2 = new uint[N];
            var best = 0;

            for (var i = 0; i < N; ++i)
            {
                uint r1 = 0, r2 = 0;
                for (var j = 0; j < N; ++j)
                {
                    r1 |= (uint)img1[i][j] << j;
                    r2 |= (uint)img2[i][j] << j;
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

        public static int MinPathCost(int[][] grid, int[][] moveCost)
        {
            int m = grid.Length;
            int n = grid[0].Length;

            int[] dp = new int[n];
            for (int j = 0; j < n; j++)
                dp[j] = grid[0][j];

            for (int i = 1; i < m; i++)
            {
                int[] newDp = new int[n];

                for (int j = 0; j < n; j++)
                {
                    newDp[j] = int.MaxValue;
                    for (int k = 0; k < n; k++)
                        newDp[j] = Math.Min(newDp[j], dp[k] + moveCost[grid[i - 1][k]][j] + grid[i][j]);
                }

                dp = newDp;
            }

            int minCost = int.MaxValue;
            for (int j = 0; j < n; j++)
                minCost = Math.Min(minCost, dp[j]);

            return minCost;
        }

        public static bool ContainsCicleDFS<T>(T[][] grid)
        {
            int N = grid.Length;
            int M = grid[0].Length;
            bool[,] visited = new bool[N, M];

            for (int i = 0; i < N; ++i)
            {
                for (int j = 0; j < M; ++j)
                {
                    if (!visited[i, j] && DFSHelper(grid, i, j, visited))
                    {
                        return true;
                    }
                }
            }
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

                    foreach (var vector in directions)
                    {
                        int newX = currentX + vector[0];
                        int newY = currentY + vector[1];

                        if (newX == prevX && newY == prevY) continue;

                        if (newX < 0 || newY < 0 || newX >= N || newY >= M) continue;

                        if (!grid[newX][newY].Equals(targetChar)) continue;

                        if (visited[newX, newY]) return true;

                        visited[newX, newY] = true;
                        stack.Push((newX, newY, currentX, currentY));
                    }
                }

                return false;
            }
        }

        public static bool ContainsCicleBFS<T>(T[][] grid)
        {
            int N = grid.Length;
            int M = grid[0].Length;
            bool[,] visited = new bool[N, M];

            for (int i = 0; i < N; ++i)
            {
                for (int j = 0; j < M; ++j)
                {
                    if (!visited[i, j] && BFSHelper(grid, i, j, visited))
                    {
                        return true;
                    }
                }
            }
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

                    foreach (var vector in directions)
                    {
                        int newX = currentX + vector[0];
                        int newY = currentY + vector[1];

                        if (newX == prevX && newY == prevY) continue;
                        if (newX < 0 || newY < 0 || newX >= N || newY >= M) continue;

                        if (!grid[newX][newY].Equals(targetChar)) continue;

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
            int n = grid.Length;

            if (grid[0][0] == 1 || grid[n - 1][n - 1] == 1)
                return -1;

            Queue<(int, int)> queue = new Queue<(int, int)>();
            queue.Enqueue((0, 0));
            grid[0][0] = 1;

            int pathLength = 1;

            while (queue.Count > 0)
            {
                int size = queue.Count;

                for (int i = 0; i < size; i++)
                {
                    var (x, y) = queue.Dequeue();

                    if (x == n - 1 && y == n - 1)
                        return pathLength;

                    foreach (var direction in directions)
                    {
                        int newX = x + direction[0];
                        int newY = y + direction[1];

                        if (newX >= 0 && newX < n && newY >= 0 && newY < n && grid[newX][newY] == 0)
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

        public static int[] FallBalls(int[][] grid)
        {
            if (grid == null)
                throw new ArgumentNullException(nameof(grid));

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
    }
}
