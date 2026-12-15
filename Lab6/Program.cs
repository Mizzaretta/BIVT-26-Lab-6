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

            string text = "1 июля 2015 года Греция объявила о дефолте по государственному долгу, став первой развитой страной в истории, " +
            $"которая не смогла выплатить свои долговые обязательства в полном объеме. Сумма дефолта составила порядка {1.6} миллиарда евро или {1.9} миллиарда долларов. " +
            "Этому предшествовали долгие переговоры с международными кредиторами, такими как Международный валютный фонд (МВФ), " +
            "Европейский центральный банк (ЕЦБ) и Европейская комиссия (ЕК), о программах финансовой помощи и реструктуризации долга. " +
            "Основными причинами дефолта стали недостаточная эффективность реформ, направленных на улучшение финансовой стабильности страны, " +
            "а также политическая нестабильность, что вызвало потерю доверия со стороны международных инвесторов и кредиторов. " +
            "Последствия дефолта оказались глубокими и долгосрочными: сокращение кредитного рейтинга страны, " +
            "увеличение затрат на заемный капитал, рост стоимости заимствований и утрата доверия со стороны международных инвесторов.";
            string textSmall = "123456";

            char[] separators = new char[] { ' ', '.', '!', '?', ',', ':', '\"', ';', '–', '(', ')', '[', ']', '{', '}', '/', '\\' };
            int lineSize = 50;


            string[] words = text.Split();
            StringBuilder sb = new StringBuilder();

            int count = 0;

            for (int i = 0; i < words.Length; i++)
            {
                    count += words[i].Length + 1;
                if (count - 1 > lineSize)
                {
                    sb.AppendLine();

                    if (words[i].Length > lineSize)
                        sb.Append(words[i] + " ");
                    else
                    {
                        count = 0;
                        i--;
                    }
                } else
                    sb.Append(words[i] + " ");
            }

            string[] answer = sb.ToString().Split('\n');

            for (int i = 0; i < answer.Length; i++)
            {
                answer[i] = answer[i].Trim();
                answer[i] = AddSpaces(answer[i], lineSize);
            }

            //Print(words);
            Console.WriteLine(sb);
            Console.WriteLine();
            foreach(string line in answer)
                Console.WriteLine(line);

            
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
    }
}
