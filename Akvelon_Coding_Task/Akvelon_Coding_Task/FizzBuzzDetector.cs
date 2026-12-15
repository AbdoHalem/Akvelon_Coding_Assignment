using System.Text;
using static Akvelon_Coding_Task.Program;

namespace Akvelon_Coding_Task;

public static class FizzBuzzDetector
{
    private const int MinLength = 7;
    private const int MaxLength = 100;

    /// <summary>
    /// Determines whether a character is an ASCII letter or digit.
    /// </summary>
    private static bool IsAlphanumeric(char c)
    {
        return (c >= 'a' && c <= 'z') ||
               (c >= 'A' && c <= 'Z') ||
               (c >= '0' && c <= '9');
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="s"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentNullException"></exception>
    /// <exception cref="ArgumentException"></exception>
    public static Output getOverlappings(string s)
    {
        if (s == null)
        {
            throw new ArgumentNullException(nameof(s));
        }

        if (s.Length < MinLength || s.Length > MaxLength)
        {
            throw new ArgumentException(
                "Input length must be between 7 and 100.",
                nameof(s));
        }

        StringBuilder result = new StringBuilder();

        int wordIndex = 0;
        int count = 0;
        int i = 0;

        while (i < s.Length)
        {
            if (!IsAlphanumeric(s[i]))
            {
                result.Append(s[i]);
                i++;
                continue;
            }

            int start = i;

            // Find the end of the current word
            while (i < s.Length)
            {
                if (IsAlphanumeric(s[i]))
                {
                    i++;
                }
                else if (s[i] == '\'' && i > start && i + 1 < s.Length
                            && IsAlphanumeric(s[i + 1]))
                {
                    i++;    // Treat contractions such as "It's" as one word
                }
                else
                {
                    break;
                }
            }

            wordIndex++;

            if (wordIndex % 3 == 0 && wordIndex % 5 == 0)
            {
                result.Append("FizzBuzz");
                count++;
            }
            else if (wordIndex % 3 == 0)
            {
                result.Append("Fizz");
                count++;
            }
            else if (wordIndex % 5 == 0)
            {
                result.Append("Buzz");
                count++;
            }
            else
            {
                for (int j = start; j < i; j++)
                {
                    result.Append(s[j]);
                }
            }
        }

        return new Output { Result = result.ToString(), Count = count };
    }
}