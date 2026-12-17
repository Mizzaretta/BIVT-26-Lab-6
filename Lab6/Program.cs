using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Lab6
{
    public class Program
    {
        public static void Main()
        {

            string text = "Двигатель самолета – это сложная инженерная конструкция, обеспечивающая подъем, управление и движение в воздухе! " +
            "Он состоит из множества компонентов, каждый из которых играет важную роль в общей работе механизма. " +
            "Внутреннее устройство двигателя включает в себя компрессор, камеру сгорания, турбину и системы управления и охлаждения. " +
            "Принцип работы основан на воздушно-топливной смеси, которая подвергается сжатию, воспламенению и расширению, обеспечивая движение воздушного судна.";
            string textSmall = "123456";

            int maxVowels = 1;

            char[] Syllabes = { 'А', 'Е', 'Ё', 'И', 'О', 'У', 'Ы', 'Э', 'Ю', 'Я', 'A', 'E', 'Y', 'U', 'O', 'I' };

            string[] words = GetWords(text);

            for (int i = 0; i < words.Length; i++)
            {
                int count = 0;
                for (int j = 0; j < words[i].Length; j++)
                {
                    if (Syllabes.Contains(Char.ToUpper(words[i][j])))
                    {
                        count++;
                    }
                }
                maxVowels = Math.Max(maxVowels, count);
            }
            Console.WriteLine();
            Console.WriteLine(maxVowels);
            int[,] answer = new int[maxVowels, 2];
            for (int i = 0; i < answer.GetLength(0); i++)
                answer[i, 0] = i + 1;

            for (int i = 0; i < words.Length; i++)
            {
                int count = 0;
                for (int j = 0; j < words[i].Length; j++)
                {
                    if (Syllabes.Contains(Char.ToUpper(words[i][j])))
                    {
                        count++;
                    }
                }
                if (count == 0)
                    count = 1;
                answer[count - 1, 1]++;
            }

            Print(answer);
            Print(GetWords(text));

        }

        private static void Print(string[] text)
        {
            Console.Write(string.Join("|", text));
        }

        private static void Print(char[] charArr)
        {
            Console.Write(string.Join("|", charArr));
        }

        private static void Print(int[,] matrix)
        {
            for (int i = 0; i < matrix.GetLength(0); i++)
            { 
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    Console.Write($"{matrix[i,j], 4}");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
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

            for (int i = start; i <= (end-start) / 2 + start; i++)
            {
                (charArr[i], charArr[end - i]) = (charArr[end - i], charArr[i]);
            }

            string textOut = new string(charArr);

            return textOut;
        }

        public static string Reverse(string text)
        {
            int n = text.Length;

            char[] charArr = new char[n];

            for (int i = 0; i < n; i++)
            {
                charArr[i] = text[i];
            }

            for (int i = 0; i < n / 2; i++)
            {
                (charArr[i], charArr[n - 1 - i]) = (charArr[n - 1 - i], charArr[i]);
            }

            string textOut = new string(charArr);

            return textOut;
        }

        public static string AddSpaces(string input, int lineSize)
        {
            if (lineSize < input.Length) return input;
            string[] words = input.Split();

            if (words.Length < 2) return input;

            int spaces = lineSize - input.Length;

            int index = 0;
            while (spaces > 0)
            {
                words[index] = words[index] + " ";
                spaces--;
                index++;
                if (index >= words.Length - 1)
                {
                    index = 0;
                }
            }

            return string.Join(" ", words);
        }

        public static string[] GetWords(string text)
        {
            char[] separators = new char[] { ' ', '.', '!', '?', ',', ':', '\"', ';', '–', '(', ')', '[', ']', '{', '}', '/', '\\' };

            string[] badWords = text.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            StringBuilder goodWords = new StringBuilder();

            for (int i = 0; i < badWords.Length; i++)
            {
                if (Char.IsLetter(badWords[i][0]))
                    goodWords.Append(badWords[i]+" ");
            }

            return goodWords.ToString().Trim().Split();
        }
    }
}
