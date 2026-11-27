public class Tree
{
    public string Value { get; }
    public List<Tree> Children { get; } = new List<Tree>();

    public Tree(string value, params Tree[] children)
    {
        Value = value;
        Children.AddRange(children);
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
            var newTree = FromPov(child, from);
            if (newTree != null)
            {
                return newTree;
            }
        }

        return null;
    }

    public static IEnumerable<string> PathTo(string from, string to, Tree tree)
    {
        if (tree.Value == to)
        {
            yield return to;
            yield break;
        }

        foreach (var child in tree.Children)
        {
            foreach (var node in PathTo(from, to, child))
            {
                yield return node;
                if (node == to)
                {
                    yield break;
                }
            }
        }
    }
}