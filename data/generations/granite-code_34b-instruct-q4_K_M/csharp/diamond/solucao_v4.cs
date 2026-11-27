public static class Diamond
{
    public static string Make(char target)
    {
        var result = new List<string>();
        var start = 'A';
        var end = 'Z';
        var size = end - start + 1;
        var top = new Queue<char>();
        var bottom = new Queue<char>();
        var mid = (size - 1) / 2;
        var space = new string(' ', mid);

        for (var i = 0; i < size; i++)
        {
            if (i == 0 || i == size - 1)
            {
                result.Add(space + start + space);
            }
            else
            {
                top.Enqueue(start);
                bottom.Enqueue(start);
                result.Add(space + top.Dequeue() + bottom.Peek() + space);
                result.Add(space + bottom.Dequeue() + top.Peek() + space);
            }

            start++;
        }

        return string.Join("\n", result);
    }
}