class Program
{
    static void Main()
    {
        // დავალება 1

        Console.WriteLine(AlphabetIndex("Wow, does that work?"));

        // დავალება 2

        // დავალება 3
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
}