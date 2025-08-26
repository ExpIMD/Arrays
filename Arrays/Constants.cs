namespace IMD
{
    public static class Constants
    {
        public static readonly double EPSILON = 1e-12;
        public static readonly double PI = 3.1415926535897932384626433832795;
        public static readonly double E = 2.7182818284590452353602874713527;
        public static readonly double PHI = 1.6180339887498948482;

        public static readonly short[][] JAGGED_DIRECTIONS = new short[][] {
            new short[] { 0, 1 },
            new short[] { 1, 0 },
            new short[] { 0, -1 },
            new short[] { -1, 0 }
        };

        public static readonly short[,] MATRIX_DIRECTIONS = new short[,] {
            { 0, 1 },
            { 1, 0 },
            { 0, -1 },
            { -1, 0 }
        };

        public static readonly Dictionary<char, string> PHONE_DIGITS = new Dictionary<char, string>(){
            { '2', "abc" },
            { '3', "def" },
            { '4', "ghi" },
            { '5', "jkl" },
            { '6', "mno" },
            { '7', "pqrs" },
            { '8', "tuv" },
            { '9', "wxyz" }
        };
    }
}
