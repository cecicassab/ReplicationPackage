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
        List<T> reversedList = new List<T>();
        for (int i = input.Count - 1; i >= 0; i--)
        {
            reversedList.Add(input[i]);
        }
        return reversedList;
    }

    public static List<TOut> Map<TIn, TOut>(List<TIn> input, Func<TIn, TOut> map)
    {
        List<TOut> mappedList = new List<TOut>();
        foreach (var item in input)
        {
            mappedList.Add(map(item));
        }
        return mappedList;
    }

    public static List<T> Filter<T>(List<T> input, Func<T, bool> predicate)
    {
        List<T> filteredList = new List<T>();
        foreach (var item in input)
        {
            if (predicate(item))
            {
                filteredList.Add(item);
            }
        }
        return filteredList;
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
        List<T> concatenatedList = new List<T>();
        foreach (var list in input)
        {
            concatenatedList.AddRange(list);
        }
        return concatenatedList;
    }

    public static List<T> Append<T>(List<T> left, List<T> right)
    {
        List<T> appendedList = new List<T>(left);
        appendedList.AddRange(right);
        return appendedList;
    }
}