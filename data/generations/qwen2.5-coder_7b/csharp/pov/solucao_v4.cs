using System;
using System.Collections.Generic;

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
        var root = FindNode(tree, from);
        if (root == null) throw new ArgumentException("Node not found in the tree.");

        var newRoot = new Tree(root.Value);
        var queue = new Queue<(Tree, Tree)>();
        queue.Enqueue((root, newRoot));

        while (queue.Count > 0)
        {
            var (current, parent) = queue.Dequeue();
            foreach (var child in current.Children)
            {
                if (child.Value == from)
                {
                    parent.Children.Add(child);
                }
                else
                {
                    var newChild = new Tree(child.Value);
                    parent.Children.Add(newChild);
                    queue.Enqueue((child, newChild));
                }
            }
        }

        return newRoot;
    }

    public static IEnumerable<string> PathTo(string from, string to, Tree tree)
    {
        var path = new List<string>();
        var visited = new HashSet<string>();
        if (!FindPath(tree, from, to, path, visited))
        {
            throw new ArgumentException("Path not found in the tree.");
        }
        return path;
    }

    private static Tree FindNode(Tree node, string value)
    {
        if (node.Value == value) return node;
        foreach (var child in node.Children)
        {
            var result = FindNode(child, value);
            if (result != null) return result;
        }
        return null;
    }

    private static bool FindPath(Tree node, string from, string to, List<string> path, HashSet<string> visited)
    {
        if (node.Value == from)
        {
            path.Add(node.Value);
            return true;
        }

        visited.Add(node.Value);
        foreach (var child in node.Children)
        {
            if (!visited.Contains(child.Value) && FindPath(child, from, to, path, visited))
            {
                path.Add(node.Value);
                return true;
            }
        }
        return false;
    }
}