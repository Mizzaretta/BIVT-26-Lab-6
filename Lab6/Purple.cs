using System;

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

            for (int i = start; i < end / 2 + end % 2; i++)
            {
                (charArr[i], charArr[n - 1 - i]) = (charArr[n - 1 - i], charArr[i]);
            }

            string textOut = new string(charArr);

            return textOut;
        }

        #endregion

        public string Task1(string text)
        {
            string answer = null;
            
            // code here


            
            // end

            return answer;
        }
        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;
            
            // code here

            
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