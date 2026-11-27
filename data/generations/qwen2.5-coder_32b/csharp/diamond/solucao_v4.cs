public static class Diamond
{
    public static string Make(char target)
    {
        if (!char.IsLetter(target) || char.IsLower(target))
            throw new ArgumentException("Input must be an uppercase letter.");

        int size = 2 * (target - 'A') + 1;
        char[] diamond = new char[size * size];
        int mid = size / 2;

        for (int i = 0; i <= mid; i++)
        {
            char letter = (char)('A' + i);
            int offset = target - letter;
            diamond[mid - offset + mid * i] = letter;
            diamond[mid + offset + mid * i] = letter;
        }

        for (int i = mid + 1; i < size; i++)
        {
            diamond[i * size] = diamond[(size - i - 1) * size];
            diamond[i * size + size - 1] = diamond[(size - i - 1) * size + size - 1];
            for (int j = 1; j < size - 1; j++)
            {
                diamond[i * size + j] = diamond[(size - i - 1) * size + j];
            }
        }

        return new string(diamond).Replace('\0', ' ');
    }
}