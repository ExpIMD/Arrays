using System.Security.Cryptography;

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

    }
}
