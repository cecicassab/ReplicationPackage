using System;
using System.Collections.Generic;
using System.Linq;

public class Tree
{
    public string Value { get; }
    public List<Tree> Children { get; }

    public Tree(string value, params Tree[] children)
    {
        Value = value;
        Children = children.ToList();
    }
}

public static class Pov
{
    public static Tree FromPov(Tree tree, string from)
    {
        if (tree == null) return null;
        if (tree.Value == from) return new Tree(from, Reparent(tree, null, from).ToArray());

        var parent = FindParent(tree, from);
        if (parent == null) return null;

        var newRoot = new Tree(from, Reparent(parent, null, from).ToArray());
        var current = newRoot;
        var path = GetPathTo(tree, parent.Value, from);

        for (int i = path.Count - 2; i >= 0; i--)
        {
            var nextNode = new Tree(path[i], Reparent(FindNode(tree, path[i]), null, path[i + 1]).ToArray());
            current.Children.Add(nextNode);
            current = nextNode;
        }

        return newRoot;
    }

    private static List<Tree> Reparent(Tree node, Tree parent, string from)
    {
        var newChildren = new List<Tree>();
        foreach (var child in node.Children)
        {
            if (child.Value != parent?.Value && child.Value != from)
            {
                newChildren.Add(new Tree(child.Value, Reparent(child, node, from).ToArray()));
            }
        }
        if (parent != null && parent.Value != from)
        {
            newChildren.Add(parent);
        }
        return newChildren;
    }

    private static Tree FindParent(Tree tree, string value)
    {
        foreach (var child in tree.Children)
        {
            if (child.Value == value) return tree;
            var result = FindParent(child, value);
            if (result != null) return result;
        }
        return null;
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

    private static List<string> GetPathTo(Tree tree, string from, string to)
    {
        var path = new List<string>();
        FindPath(tree, from, to, path);
        return path;
    }

    private static bool FindPath(Tree node, string from, string to, List<string> path)
    {
        if (node == null) return false;
        path.Add(node.Value);
        if (node.Value == to) return true;
        foreach (var child in node.Children)
        {
            if (FindPath(child, from, to, path)) return true;
        }
        if (path.Last() != from) path.RemoveAt(path.Count - 1);
        return false;
    }

    public static IEnumerable<string> PathTo(string from, string to, Tree tree)
    {
        var path = new List<string>();
        FindPath(tree, from, to, path);
        return path;
    }
}