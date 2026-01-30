using System.Text;

namespace StringUtilities1;

public class StringUtilities1
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
    }

    /// <summary>
    /// Rotates the given text by the specified number of steps.
    /// </summary>
    /// <param name="text">The text to be rotated</param>
    /// <param name="stepCount">Number of steps to rotate the text, positive for right shift, negative for left shift</param>
    /// <returns>The rotated text</returns>
    public static string Rotate(string text, int stepCount)
    {
        if (text.Length == 0)
        { // handle empty input (and null)
            return "";
        }
        int leftStepCount = FloorMod(-stepCount, text.Length);
        return text[leftStepCount..] + text[0..leftStepCount];
    }

    /// <summary>
    /// Interlaces two strings by joining their characters like the teeth of a zipper.
    /// </summary>
    /// <param name="text1"></param>
    /// <param name="text2"></param>
    /// <returns>The interlaced string</returns>
    public static string Interlace(string text1, string text2)
    {
        StringBuilder result = new();
        int i;
        for (i = 0; i < text1.Length && i < text2.Length; i++)
        {
            result.Append(text1[i]).Append(text2[i]);
        }
        return result.Append(text1[i..]).Append(text2[i..]).ToString(); // append remaining chars
    }

    /// <summary>
    /// An alternative solution based on <code>StringBuilder.insert(int, char)</code>
    /// </summary>
    /// <param name="s1">first string</param>
    /// <param name="s2">second string</param>
    /// <returns>the interlaced string</returns>
    public static string Interlace2(string s1, string s2)
    {
        string shorter = s1.Length <= s2.Length ? s1 : s2;
        var sb = new StringBuilder(s1 == shorter ? s2 : s1); // start from the longer string
        for (int i = 0, p = s1 == shorter ? 0 : 1; i < shorter.Length; i++, p += 2)
        { // insert chars of the shorter string
            sb.Insert(p, shorter[i]);
        }
        return sb.ToString();
    }

    private static int FloorMod(int a, int b)
    {
        return (a % b + b) % b;
    }
}
