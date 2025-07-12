using System.Net.Http.Headers;

var inputString = "abcabcbb";

var maxSubstringLength = LengthOfLongestSubstring(inputString);

Console.WriteLine($"The length of the longest substring without repeating characters is: {maxSubstringLength}");

Console.ReadLine();

static int LengthOfLongestSubstring(string inputString)
{
    var charSet = new HashSet<char>();
    int startIndex = 0, maxSubstringLength = 0;

    for (int endIndex = 0; endIndex < inputString.Length; endIndex++)
    {
        while (charSet.Contains(inputString[endIndex]))
        {
            charSet.Remove(inputString[startIndex]);
            startIndex++;
        }

        charSet.Add(inputString[endIndex]);
        int currentLength = endIndex - startIndex + 1;

        if(currentLength > maxSubstringLength)
            maxSubstringLength = currentLength;
    }

    return maxSubstringLength;
}
