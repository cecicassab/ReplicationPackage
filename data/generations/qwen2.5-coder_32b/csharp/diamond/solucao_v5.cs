public static class Diamond
{
    public static string Make(char target)
    {
        if (!char.IsLetter(target) || char.IsLower(target))
        {
            throw new ArgumentException("Input must be an uppercase letter.");
        }

        int size = 2 * (target - 'A') + 1;
        char[] diamond = new char[size * size];
        int mid = target - 'A';

        for (int i = 0; i <= mid; i++)
        {
            int position = i * size + mid - i;
            diamond[position] = (char)('A' + i);
            diamond[position + 2 * i] = (char)('A' + i);
        }

        for (int i = mid - 1; i >= 0; i--)
        {
            int position = (size - i - 1) * size + mid - i;
            diamond[position] = (char)('A' + i);
            diamond[position + 2 * i] = (char)('A' + i);
        }

        return new string(diamond).Replace('\0', ' ');
    }
}