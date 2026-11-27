To solve this problem, we need to convert a given number into its English word representation. The number can range from 0 up to 999,999,999,999, which requires handling up to 12 digits. The approach involves breaking down the number into manageable parts and converting each part into words, then combining these parts with appropriate scale words (like thousand, million, billion).

### Approach
1. **Handle Zero Case**: If the input number is zero, directly return "zero".
2. **Split into Groups**: Divide the number into groups of three digits starting from the right. Each group will be processed separately.
3. **Convert Three-Digit Groups**: For each group of three digits, convert it into words. This involves handling hundreds, tens, and ones places.
4. **Scale Words**: Each group of three digits is associated with a scale word (e.g., thousand, million, billion) based on its position.
5. **Combine Results**: Combine the converted words of each group with their respective scale words to form the final result.

### Solution Code
```csharp
public static class Say
{
    public static string InEnglish(long number)
    {
        if (number == 0)
            return "zero";
        
        List<int> groups = new List<int>();
        long num = number;
        while (num > 0)
        {
            groups.Add((int)(num % 1000));
            num /= 1000;
        }
        
        string[] scales = { "", "thousand", "million", "billion" };
        List<string> parts = new List<string>();
        
        for (int i = groups.Count - 1; i >= 0; i--)
        {
            int group = groups[i];
            string groupWords = ConvertThreeDigits(group);
            if (groupWords != "")
            {
                parts.Add(groupWords + " " + scales[i]);
            }
        }
        
        string result = string.Join(" ", parts).Trim();
        return result;
    }
    
    private static string ConvertThreeDigits(int number)
    {
        if (number == 0)
            return "";
        
        string result = "";
        int hundreds = number / 100;
        int remainder = number % 100;
        
        if (hundreds > 0)
        {
            result += ones[hundreds] +