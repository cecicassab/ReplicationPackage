public static class ListOps
{
    public static int Length<T>(List<T> input)
    {
        int count = 0;
        foreach (var item in input)
        {
            count++;
        }
        return count;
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
        foreach (var item in input)
        {
            result.Add(map(item));
        }
        return result;
    }

    public static List<T> Filter<T>(List<T> input, Func<T, bool> predicate)
    {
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
        TOut accumulator = start;
        foreach (var item in input)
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
        foreach (var sublist in input)
        {
            foreach (var item in sublist)
            {
                result.Add(item);
            }
        }
        return result;
    }

    public static List<T> Append<T>(List<T> left, List<T> right)
    {
        List<T> combined = new List<T>();
        foreach (var item in left)
        {
            combined.Add(item);
        }
        foreach (var item in right)
        {
            combined.Add(item);
        }
        return combined;
    }
}