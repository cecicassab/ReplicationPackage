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
        var node = FindNode(tree, from);
        if (node == null) return null;

        var newRoot = new Tree(node.Value);
        var parentMap = new Dictionary<string, Tree>();

        foreach (var child in node.Children)
        {
            parentMap[child.Value] = newRoot;
            AddChild(newRoot, child.Value, child.Children);
        }

        return newRoot;
    }

    private static Tree FindNode(Tree tree, string value)
    {
        if (tree.Value == value) return tree;
        foreach (var child in tree.Children)
        {
            var result = FindNode(child, value);
            if (result != null) return result;
        }
        return null;
    }

    private static void AddChild(Tree parent, string value, Tree[] children)
    {
        var child = new Tree(value);
        parent.Children.Add(child);
        foreach (var grandChild in children)
        {
            AddChild(child, grandChild.Value, grandChild.Children);
        }
    }

    public static IEnumerable<string> PathTo(string from, string to, Tree tree)
    {
        var fromNode = FindNode(tree, from);
        var toNode = FindNode(tree, to);
        if (fromNode == null || toNode == null) yield break;

        var path = new List<string>();
        FindPath(fromNode, toNode, path);
        yield return string.Join("->", path);
    }

    private static bool FindPath(Tree node, Tree target, List<string> path)
    {
        if (node == null) return false;
        if (node == target)
        {
            path.Add(node.Value);
            return true;
        }

        path.Add(node.Value);
        foreach (var child in node.Children)
        {
            if (FindPath(child, target, path)) return true;
        }
        path.RemoveAt(path.Count - 1);
        return false;
    }
}