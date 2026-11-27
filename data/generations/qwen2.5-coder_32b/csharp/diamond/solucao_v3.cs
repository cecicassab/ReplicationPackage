public static class Diamond
{
    public static string Make(char target)
    {
        if (target < 'A' || target > 'Z')
            throw new ArgumentException("Input must be a letter between 'A' and 'Z'.");

        int size = 2 * (target - 'A') + 1;
        char[] result = new char[size * size];
        int mid = target - 'A';

        for (int i = 0; i <= mid; i++)
        {
            int pos = i * size + mid - i;
            result[pos] = (char)('A' + i);
            result[pos + 2 * i] = (char)('A' + i);
        }

        for (int i = mid - 1; i >= 0; i--)
        {
            int pos = (size - i - 1) * size + mid - i;
            result[pos] = (char)('A' + i);
            result[pos + 2 * i] = (char)('A' + i);
        }

        return new string(result).Replace('\0', ' ');
    }
}