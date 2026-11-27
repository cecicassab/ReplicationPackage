public class Tree
{
    public string Value { get; }
    public List<Tree> Children { get; }

    public Tree(string value, params Tree[] children)
    {
        Value = value;
        Children = new List<Tree>(children);
    }
}

public static class Pov
{
    public static Tree FromPov(Tree tree, string from)
    {
        var path = PathTo(from, tree.Value, tree).ToList();
        var newRoot = new Tree(from);
        var current = newRoot;

        foreach (var node in path.Skip(1))
        {
            var child = new Tree(node);
            current.Children.Add(child);
            current = child;
        }

        foreach (var child in tree.Children)
        {
            if (child.Value != from)
            {
                current.Children.Add(child);
            }
        }

        return newRoot;
    }

    public static IEnumerable<string> PathTo(string from, string to, Tree tree)
    {
        if (tree.Value == from)
        {
            yield return from;
        }
        else
        {
            foreach (var child in tree.Children)
            {
                foreach (var path in PathTo(from, to, child))
                {
                    yield return path;
                }
            }
        }
    }
}