namespace IMD
{
    public class Array
    {
        // PRINTING METHODS
        public static void Print<T>(T[] array, string separator = " ")
        {
            if (separator == null)
                throw new ArgumentNullException(nameof(separator));

            foreach (var x in array)
                Console.Write(x + separator);
        }
        public static void Println<T>(T[] array, string separator = " ")
        {
            Print(array, separator);
            Console.WriteLine();
        }

        // OTHER METHODS

        public static bool BinaryExist<T>(T[] array, T target) where T : IComparable<T>
        {
            if (array == null || array.Length == 0)
                return false;

            int left = 0;
            int right = array.Length - 1;

            while (left <= right)
            {
                int middle = left + (right - left) / 2;
                int comparison = array[middle].CompareTo(target);

                if (comparison == 0) return true;
                else if (comparison < 0) left = middle + 1;
                else right = middle - 1;
            }

            return false;
        }

        public static IList<IList<int>> BFSCombinationSum(int[] array, int target)
        {
            IList<IList<int>> result = new List<IList<int>>();
            System.Array.Sort(array);

            Queue<(int sum, List<int> combination, int start)> queue = new Queue<(int, List<int>, int)>();
            queue.Enqueue((0, new List<int>(), 0));

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                int currentSum = current.sum;
                List<int> currentCombination = current.combination;
                int startIndex = current.start;

                if (currentSum == target)
                {
                    result.Add(new List<int>(currentCombination));
                    continue;
                }

                for (int i = startIndex; i < array.Length; ++i)
                {
                    int newSum = currentSum + array[i];

                    if (newSum > target)
                        break;

                    List<int> newCombination = new List<int>(currentCombination);
                    newCombination.Add(array[i]);

                    queue.Enqueue((newSum, newCombination, i));
                }
            }

            return result;
        }
        public IList<IList<int>> DFSCombinationSum(int[] candidates, int target)
        {
            IList<IList<int>> result = new List<IList<int>>();
            System.Array.Sort(candidates);

            Stack<(int sum, List<int> combination, int start)> stack = new Stack<(int, List<int>, int)>();
            stack.Push((0, new List<int>(), 0));

            while (stack.Count > 0)
            {
                var current = stack.Pop();
                int currentSum = current.sum;
                List<int> currentCombination = current.combination;
                int startIndex = current.start;

                if (currentSum == target)
                {
                    result.Add(new List<int>(currentCombination));
                    continue;
                }

                for (int i = candidates.Length - 1; i >= startIndex; i--)
                {
                    int newSum = currentSum + candidates[i];

                    if (newSum > target)
                        continue;

                    List<int> newCombination = new List<int>(currentCombination);
                    newCombination.Add(candidates[i]);

                    stack.Push((newSum, newCombination, i));
                }
            }

            return result;
        }

        public static int FirstMissingPositive(int[] array)
        {
            if (array == null) throw new ArgumentNullException(nameof(array));

            int N = array.Length;

            for (int i = 0; i < N; i++) // Rearrange the numbers to the correct position in the array
                while (array[i] > 0 && array[i] <= N && array[array[i] - 1] != array[i])
                    IMD.HelperMethods.Swap(ref array[i], ref array[array[i] - 1]);

            for (int i = 0; i < N; i++)
                if (array[i] != i + 1)
                    return i + 1;

            return N + 1;
        }

        private static Dictionary<char, string> phoneDigits = new Dictionary<char, string>(){
            { '2', "abc" },
            { '3', "def" },
            { '4', "ghi" },
            { '5', "jkl" },
            { '6', "mno" },
            { '7', "pqrs" },
            { '8', "tuv" },
            { '9', "wxyz" }
        };

        public static IList<string> PhoneLetterCombination(string digits)
        {
            if (string.IsNullOrEmpty(digits)) throw new ArgumentNullException(nameof(digits));

            List<string> result = new List<string>();

            Queue<string> queue = new Queue<string>();
            queue.Enqueue("");

            foreach (char digit in digits)
            {
                if (!phoneDigits.ContainsKey(digit)) continue;

                int currentSize = queue.Count;
                string letters = phoneDigits[digit];

                for (int i = 0; i < currentSize; ++i)
                {
                    string currentCombination = queue.Dequeue();

                    foreach (char letter in letters)
                        queue.Enqueue(currentCombination + letter);
                }
            }

            result.AddRange(queue);
            return result;
        }

        public static IList<IList<string>> GroupAnagrams(string[] array)
        {
            if (array == null)
                throw new ArgumentNullException(nameof(array));

            Dictionary<string, IList<string>> dict = new Dictionary<string, IList<string>>();

            foreach (var str in array)
            {
                char[] chars = str.ToCharArray();
                System.Array.Sort(chars);
                string key = new string(chars);

                if (!dict.ContainsKey(key)) dict[key] = new List<string>();
                dict[key].Add(str);
            }

            return new List<IList<string>>(dict.Values);

        }

        public static int FindDuplicate(int[] array) // Floyd's algorithm
        {
            if (array == null)
                throw new ArgumentNullException(nameof(array));

            int slow = array[0];
            int fast = array[0];

            do
            {
                slow = array[slow];
                fast = array[array[fast]];
            } while (slow != fast);

            slow = array[0];
            while (slow != fast)
            {
                slow = array[slow];
                fast = array[fast];
            }

            return slow;
        }

        public static int MaxCount(int[] banned, int n, int maxSum)
        {
            if (banned == null)
                throw new ArgumentNullException(nameof(banned));

            var bannedArray = new bool[n + 1];
            foreach (var x in banned)
            {
                if (x > n)
                    continue;
                bannedArray[x] = true;
            }
            var i = 1;
            var sum = 0;
            var count = 0;
            while (i <= n)
            {
                if (sum + i > maxSum)
                    break;

                if (bannedArray[i])
                {
                    i++;
                    continue;
                }

                sum += i;
                ++count;
                ++i;
            }

            return count;
        }

        public static IList<IList<string>> SolveNQueens(int n)
        {
            if (n < 0)
                throw new ArgumentOutOfRangeException(nameof(n));

            var solutions = new List<IList<string>>();
            var board = new char[n][];

            for (int i = 0; i < n; i++)
            {
                board[i] = new char[n];
                for (int j = 0; j < n; j++)
                    board[i][j] = '.';
            }

            PlaceQueens(solutions, board, 0, n);
            return solutions;

            void PlaceQueens(IList<IList<string>> solutions, char[][] board, int row, int n)
            {
                if (row == n)
                {
                    var solution = new List<string>();
                    foreach (var r in board)
                        solution.Add(new string(r));
                    solutions.Add(solution);
                    return;
                }

                for (int col = 0; col < n; ++col)
                {
                    if (IsSafe(board, row, col, n))
                    {
                        board[row][col] = 'Q';
                        PlaceQueens(solutions, board, row + 1, n);
                        board[row][col] = '.';
                    }
                }
            }

            bool IsSafe(char[][] board, int row, int col, int n)
            {
                if (board == null)
                    throw new ArgumentNullException(nameof(board));
                if (row < 0)
                    throw new ArgumentOutOfRangeException(nameof(row));
                if (col < 0)
                    throw new ArgumentOutOfRangeException(nameof(col));
                if (n < 0)
                    throw new ArgumentOutOfRangeException(nameof(n));


                for (int i = 0; i < row; ++i)
                    if (board[i][col] == 'Q')
                        return false;

                for (int i = row - 1, j = col - 1; i >= 0 && j >= 0; --i, --j)
                    if (board[i][j] == 'Q')
                        return false;

                for (int i = row - 1, j = col + 1; i >= 0 && j < n; --i, ++j)
                    if (board[i][j] == 'Q')
                        return false;

                return true;
            }
        }

        public static int TotalNQueens(int n)
        {
            if (n < 0)
                throw new ArgumentOutOfRangeException(nameof(n));

            return PlaceQueens(0, new bool[n], new bool[2 * n], new bool[2 * n]);

            int PlaceQueens(int row, bool[] cols, bool[] diag1, bool[] diag2)
            {
                if (row == cols.Length)
                    return 1;

                int count = 0;
                for (int col = 0; col < cols.Length; col++)
                {
                    if (!cols[col] && !diag1[row - col + cols.Length] && !diag2[row + col])
                    {
                        cols[col] = true;
                        diag1[row - col + cols.Length] = true;
                        diag2[row + col] = true;

                        count += PlaceQueens(row + 1, cols, diag1, diag2);

                        cols[col] = false;
                        diag1[row - col + cols.Length] = false;
                        diag2[row + col] = false;
                    }
                }

                return count;
            }
        }

        public static long UniquePaths(int m, int n)
        {
            if (m < 0)
                throw new ArgumentOutOfRangeException(nameof(m));
            if (n < 0)
                throw new ArgumentOutOfRangeException(nameof(n));
            /*
            long[,] dp = new long[m, n];

            for (int i = 0; i < m; i++)
                dp[i, 0] = 1;

            for (int j = 0; j < n; j++)
                dp[0, j] = 1;

            for (int i = 1; i < m; i++)
                for (int j = 1; j < n; j++)
                    dp[i, j] = dp[i - 1, j] + dp[i, j - 1];

            return dp[m - 1, n - 1];
            */

            long result = 1;
            for (int i = 1; i < m; i++)
            {
                result *= n + i - 1;
                result /= i;
            }
            return result;
        }
        

        public static IList<int> FindDisappearedNumbers(int[] nums)
        {
            int N = nums.Length;
            int current = 1;

            bool[] map = new bool[N + 1];
            IList<int> lst = new List<int>();

            foreach (var x in nums)
                map[x] = true;
            
            while(current <= N)
            {
                if (!map[current])
                    lst.Add(current);
                ++current;
            }
            return lst;
        }

        public static int MissingNumber(int[] array)
        {
            /*
            int n = nums.Length;
            int ans = 0;
            for (int i = 1; i <= n; i++)
            {
                ans = ans ^ i;
            }
            for (int i = 0; i < n; i++)
            {
                ans = ans ^ nums[i];
            }
            return ans;
            */

            int N = array.Length;
            int T = (N * (N + 1)) / 2;
            return T - array.Aggregate((x,  y) => x + y);


        }

        
    }
}
