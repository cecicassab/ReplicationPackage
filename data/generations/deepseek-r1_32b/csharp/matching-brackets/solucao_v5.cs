public static class MatchingBrackets
{
    public static bool IsPaired(string input)
    {
        if (input == null)
        {
            return true;
        }

        Stack<char> stack = new Stack<char>();
        var closingBrackets = new Dictionary<char, char>
        {
            { ')', '(' },
            { '}', '{' },
            { ']', '[' }
        };
        var openingBrackets = new HashSet<char> { '(', '{', '[' };

        foreach (char c in input)
        {
            if (closingBrackets.ContainsKey(c))
            {
                if (stack.Count == 0)
                {
                    return false;
                }
                char expected = closingBrackets[c];
                char actual = stack.Pop();
                if (actual != expected)
                {
                    return false;
                }
            }
            else if (openingBrackets.Contains(c))
            {
                stack.Push(c);
            }
        }

        return stack.Count == 0;
    }
}