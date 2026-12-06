using System.Globalization;
using System.Text.RegularExpressions;

namespace Lab6
{
    public class Program
    {
        public static void Main()
        {

            string text = "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat.";


            string[] textArr = Regex.Split(text, @" ");

            Print(textArr);

        }

        private static void Print(string[] text)
        {
            Console.Write(string.Join("|", text));
        }

        public static string Reverse(string text, int start, int end)
        {
            string textOut = "";

            char[] chars = null;

            for (int i = start; i < end; i++)
            {

            }

            return textOut;
        }
    }
}
