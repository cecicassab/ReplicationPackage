public static class MatchingBrackets
{
    public static bool IsPaired(string input)
    {
        if (input == null)
        {
            return true;
        }

        System.Collections.Generic.Stack<char> stack = new System.Collections.Generic.Stack<char>();
        System.Collections.Generic.Dictionary<char, char> bracketMap = new System.Collections.Generic.Dictionary<char, char>
        {
            {')', '('},
            {'}', '{'},
            {']', '['}
        };

        foreach (char c in input)
        {
            if (c == '(' || c == '{' || c == '[')
            {
                stack.Push(c);
            }
            else if (c == ')' || c == '}' || c == ']')
            {
                if (stack.Count == 0)
                {
                    return false;
                }
                char top = stack.Pop();
                if (bracketMap[c] != top)
                {
                    return false;
                }
            }
        }

        return stack.Count == 0;
    }
}