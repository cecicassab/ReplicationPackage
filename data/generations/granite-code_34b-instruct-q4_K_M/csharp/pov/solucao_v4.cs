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
            return tree;

        foreach (var child in tree.Children)
        {
            var result = FromPov(child, from);
            if (result != null)
                return result;
        }

        return null;
    }

    public static IEnumerable<string> PathTo(string from, string to, Tree tree)
    {
        if (tree.Value == from)
        {
            yield return to;
            yield break;
        }

        foreach (var child in tree.Children)
        {
            foreach (var path in PathTo(from, to, child))
            {
                yield return tree.Value;
                foreach (var node in path)
                    yield return node;
                yield break;
            }
        }
    }
}