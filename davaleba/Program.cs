class Program
{
    static void Main()
    {
        // დავალება 1

        Console.WriteLine(AlphabetIndex("Wow, does that work?"));

        // დავალება 2

        Console.WriteLine(Trouble(451999277, 41177722899));

        // დავალება 3

        Console.WriteLine(PossiblePalindrome("acabbaa"));
    }

    public static string AlphabetIndex(string word)
    {
        char[] splitedWord = word.ToLower().ToCharArray();
        string numValues = "";

        foreach (var character in splitedWord)
        {
            if (character >= 'a' && character <= 'z')
            {
                numValues += $"{character - 'a' + 1} ";
            }
        }
        return numValues.Trim();
    }


    public static bool Trouble(long num1, long num2)
    {
        string s1 = num1.ToString();
        string s2 = num2.ToString();

        HashSet<char> tripleInNum1 = new HashSet<char>();

        for (int i = 0; i <= s1.Length - 3; i++)
        {
            if (s1[i] == s1[i + 1] && s1[i + 1] == s1[i + 2])
            {
                tripleInNum1.Add(s1[i]);
            }
        }

        for (int i = 0; i <= s2.Length - 2; i++)
        {
            if (s2[i] == s2[i + 1] && tripleInNum1.Contains(s2[i]))
            {
                return true;
            }
        }

        return false;
    }


    public static bool PossiblePalindrome(string text)
    {
    Dictionary<char, int> freq = new Dictionary<char, int>();

    foreach (char c in text)
    {
        if (freq.ContainsKey(c))
            freq[c]++;
        else
            freq[c] = 1;
    }

    int oddCount = 0;
    foreach (var count in freq.Values)
    {
        if (count % 2 != 0)
            oddCount++;
    }

    return oddCount <= 1;
    }
}