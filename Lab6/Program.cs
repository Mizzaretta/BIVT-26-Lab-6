using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Lab6
{
    public class Program
    {
        public static void Main()
        {

            string text = "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat.";
            string textSmall = "123456";

            string[] textArr = Regex.Split(text, @" ");

            Print(textArr);
            Console.WriteLine();
            Console.WriteLine(Reverse(textSmall, 0, textSmall.Length-2));

        }

        private static void Print(string[] text)
        {
            Console.Write(string.Join("|", text));
        }

        private static void Print(char[] charArr)
        {
            Console.Write(string.Join("|", charArr));
        }

        public static string Reverse(string text, int start, int end)
        {
            int n = text.Length;
            if (start > end) (start, end) = (end, start);
            if (start < 0 || end >= n) return null;

            char[] charArr = new char[n];

            for (int i = 0; i  < n; i++)
            {
                charArr[i] = text[i];
            }

            for (int i = start; i < (end - start)  / 2; i++)
            {
                (charArr[i], charArr[n-1-i]) = (charArr[n - 1 - i], charArr[i]);
            }

            string textOut = new string(charArr);

            return textOut;
        }
    }
}
