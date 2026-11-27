public static class ListOps
{
    public static int Length<T>(List<T> input)
    {
        if (input == null)
            return 0;
        int count = 0;
        foreach (var item in input)
        {
            count++;
        }
        return count;
    }

    public static List<T> Reverse<T>(List<T> input)
    {
        if (input == null)
            return new List<T>();
        List<T> reversed = new List<T>();
        for (int i = input.Count - 1; i >= 0; i--)
        {
            reversed.Add(input[i]);
        }
        return reversed;
    }

    public static List<TOut> Map<TIn, TOut>(List<TIn> input, Func<TIn, TOut> map)
    {
        if (input == null)
            return new List<TOut>();
        List<TOut> result = new List<TOut>();
        foreach (var item in input)
        {
            result.Add(map(item));
        }
        return result;
    }

    public static List<T> Filter<T>(List<T> input, Func<T, bool> predicate)
    {
        if (input == null)
            return new List<T>();
        List<T> filtered = new List<T>();
        foreach (var item in input)
        {
            if (predicate(item))
            {
                filtered.Add(item);
            }
        }
        return filtered;
    }

    public static TOut Foldl<TIn, TOut>(List<TIn> input, TOut start, Func<TOut, TIn, TOut> func)
    {
        if (input == null)
            return start;
        TOut acc = start;
        foreach (var item in input)
        {
            acc = func(acc, item);
        }
        return acc;
    }

    public static TOut Foldr<TIn, TOut>(List<TIn> input, TOut start, Func<TIn, TOut, TOut> func)
    {
        if (input == null)
            return start;
        TOut acc = start;
        for (int i = input.Count - 1; i >= 0; i--)
        {
            acc = func(input[i], acc);
        }
        return acc;
    }

    public static List<T> Concat<T>(List<List<T>> input)
    {
        if (input == null)
            return new List<T>();
        List<T> result = new List<T>();
        foreach (var list in input)
        {
            if (list != null)
            {
                foreach (var item in list)
                {
                    result.Add(item);
                }
            }
        }
        return result;
    }

    public static List<T> Append<T>(List<T> left, List<T> right)
    {
        List<T> result = new List<T>();
        if (left != null)
        {
            foreach (var item in left)
            {
                result.Add(item);
            }
        }
        if (right != null)
        {
            foreach (var item in right)
            {
                result.Add(item);
            }
        }
        return result;
    }
}