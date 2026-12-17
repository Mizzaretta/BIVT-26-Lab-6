using System;
using System.Text;

namespace Lab6
{
    public class Purple
    {
        #region  place for your methods (4+)

        public static string Reverse(string text, int start, int end)
        {
            int n = text.Length;
            if (start > end) (start, end) = (end, start);
            if (start < 0 || end >= n) return null;

            char[] charArr = new char[n];

            for (int i = 0; i < n; i++)
            {
                charArr[i] = text[i];
            }

            for (int i = start; i <= (end - start) / 2 + start; i++)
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
                    goodWords.Append(badWords[i] + " ");
            }

            return goodWords.ToString().Trim().Split();
        }


        #endregion

        public string Task1(string text)
        {
            string answer = null;

            // code here

            char[] separators = new char[] { ' ', '.', '!', '?', ',', ':', '\"', ';', '–', '(', ')', '[', ']', '{', '}', '/', '\\' };

            string[] words = text.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < words.Length; i++)
            {
                if (Char.IsLetter(words[i][0]))
                    words[i] = Reverse(words[i]);
            }

            StringBuilder sb = new StringBuilder();

            for (int i = 0, textI = 0; textI < text.Length;)
            {
                if (separators.Contains(text[textI]))
                {
                    sb.Append(text[textI]);
                    textI++;
                }
                else
                {
                    sb.Append(words[i]);
                    textI += words[i].Length;
                    i++;
                }

            }

            answer = sb.ToString();

            // end

            return answer;
        }
        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;

            // code here

            char[] separators = new char[] { ' ', '.', '!', '?', ',', ':', '\"', ';', '–', '(', ')', '[', ']', '{', '}', '/', '\\' };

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
                }
                else
                    sb.Append(words[i] + " ");
            }

            answer = sb.ToString().Split('\n');
            for (int i = 0; i < answer.Length; i++)
            {
                answer[i] = answer[i].Trim();
            }
            for (int i = 0; i < answer.Length - 1; i++)
            {
                answer[i] = AddSpaces(answer[i], lineSize);
            }

            // end

            return answer;
        }
        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            // code here



            // end

            return answer;
        } 
        public int[,] Task4(string text)
        {
            int[,] answer = null;

            // code here

            int maxSyllabes = 1;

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
                maxSyllabes = Math.Max(maxSyllabes, count);
            }

            answer = new int[maxSyllabes, 2];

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

            // end

            return answer;
        }

        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            int answer = 0;
            texts = null;
            
            // code here

            
            // end
            
            return answer;
        }
    }
}