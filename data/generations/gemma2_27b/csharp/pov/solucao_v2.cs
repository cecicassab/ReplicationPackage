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
        var target = FindNode(tree, from);
        if (target == null)
        {
            throw new ArgumentException($"Node '{from}' not found in the tree.");
        }

        return ReparentTree(target);
    }

    private static Tree ReparentTree(Tree target)
    {
        if (target.Children.Count == 0)
        {
            return target;
        }

        var newTree = new Tree(target.Value);
        foreach (var child in target.Children)
        {
            newTree.Children.Add(ReparentTree(child));
        }

        return newTree;
    }

    private static Tree FindNode(Tree tree, string value)
    {
        if (tree.Value == value)
        {
            return tree;
        }

        foreach (var child in tree.Children)
        {
            var found = FindNode(child, value);
            if (found != null)
            {
                return found;
            }
        }

        return null;
    }

    public static IEnumerable<string> PathTo(string from, string to, Tree tree)
    {
        var path = new List<string>();
        FindPath(tree, from, to, path);
        return path;
    }

    private static bool FindPath(Tree tree, string from, string to, List<string> path)
    {
        if (tree.Value == to)
        {
            path.Add(to);
            return true;
        }

        path.Add(tree.Value);

        foreach (var child in tree.Children)
        {
            if (FindPath(child, from, to, path))
            {
                return true;
            }
        }

        path.RemoveAt(path.Count - 1);
        return false;
    }
}