public static class ListOps
{
    public static int Length<T>(List<T> input)
    {
        return input.Count;
    }

    public static List<T> Reverse<T>(List<T> input)
    {
        List<T> reversed = new List<T>();
        for (int i = input.Count - 1; i >= 0; i--)
        {
            reversed.Add(input[i]);
        }
        return reversed;
    }

    public static List<TOut> Map<TIn, TOut>(List<TIn> input, Func<TIn, TOut> map)
    {
        List<TOut> result = new List<TOut>();
        foreach (TIn item in input)
        {
            result.Add(map(item));
        }
        return result;
    }

    public static List<T> Filter<T>(List<T> input, Func<T, bool> predicate)
    {
        List<T> filtered = new List<T>();
        foreach (T item in input)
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
        TOut accumulator = start;
        foreach (TIn item in input)
        {
            accumulator = func(accumulator, item);
        }
        return accumulator;
    }

    public static TOut Foldr<TIn, TOut>(List<TIn> input, TOut start, Func<TIn, TOut, TOut> func)
    {
        TOut accumulator = start;
        for (int i = input.Count - 1; i >= 0; i--)
        {
            accumulator = func(input[i], accumulator);
        }
        return accumulator;
    }

    public static List<T> Concat<T>(List<List<T>> input)
    {
        List<T> result = new List<T>();
        foreach (List<T> sublist in input)
        {
            if (sublist != null)
            {
                result.AddRange(sublist);
            }
        }
        return result;
    }

    public static List<T> Append<T>(List<T> left, List<T> right)
    {
        List<T> result = new List<T>();
        if (left != null)
        {
            result.AddRange(left);
        }
        if (right != null)
        {
            result.AddRange(right);
        }
        return result;
    }
}