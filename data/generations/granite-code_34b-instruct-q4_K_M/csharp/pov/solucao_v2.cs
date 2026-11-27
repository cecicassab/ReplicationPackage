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
        return new Tree(from, RecursivelyBuildTree(tree, from));
    }

    private static Tree[] RecursivelyBuildTree(Tree tree, string from)
    {
        if (tree.Value == from)
        {
            return tree.Children;
        }

        return tree.Children
            .Select(child => RecursivelyBuildTree(child, from))
            .Where(child => child != null)
            .ToArray();
    }

    public static IEnumerable<string> PathTo(string from, string to, Tree tree)
    {
        var path = new List<string>();
        RecursivelyBuildPath(tree, from, to, path);
        return path;
    }

    private static void RecursivelyBuildPath(Tree tree, string from, string to, List<string> path)
    {
        if (tree.Value == from)
        {
            path.Add(from);
            if (tree.Value == to)
            {
                return;
            }
        }

        foreach (var child in tree.Children)
        {
            RecursivelyBuildPath(child, from, to, path);
            if (path.Contains(to))
            {
                return;
            }
        }

        path.Remove(from);
    }
}