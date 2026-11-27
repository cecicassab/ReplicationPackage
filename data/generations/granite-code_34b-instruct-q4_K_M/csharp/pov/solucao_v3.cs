public class Tree
{
    public string Value { get; }
    public Tree[] Children { get; }

    public Tree(string value, params Tree[] children)
    {
        Value = value;
        Children = children;
    }
}

public static class Pov
{
    public static Tree FromPov(Tree tree, string from)
    {
        if (tree.Value == from)
        {
            return tree;
        }

        foreach (var child in tree.Children)
        {
            var result = FromPov(child, from);
            if (result != null)
            {
                return new Tree(tree.Value, result);
            }
        }

        return null;
    }

    public static IEnumerable<string> PathTo(string from, string to, Tree tree)
    {
        if (tree.Value == from)
        {
            return new[] { from };
        }

        foreach (var child in tree.Children)
        {
            var result = PathTo(from, to, child);
            if (result != null)
            {
                return new[] { tree.Value }.Concat(result);
            }
        }

        return null;
    }
}