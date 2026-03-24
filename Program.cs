using System;
using System.Diagnostics;
using System.Text;

class Program
{
    static string ReverseWords(string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        var chars = input.ToCharArray();
        int i = 0;

        while (i < chars.Length)
        {
            if (char.IsLetterOrDigit(chars[i]))
            {
                int start = i;

                while (i < chars.Length && char.IsLetterOrDigit(chars[i]))
                {
                    i++;
                }

                int end = i - 1;

                // reverse the word in place
                while (start < end)
                {
                    char tmp = chars[start];
                    chars[start] = chars[end];
                    chars[end] = tmp;
                    start++;
                    end--;
                }
            }
            else
            {
                i++;
            }
        }

        return new string(chars);
    }

    static void Main()
    {
        string test = "String; 2be reversed...";
        Debug.Assert(ReverseWords(test) == "gnirtS; eb2 desrever...");
    }
}