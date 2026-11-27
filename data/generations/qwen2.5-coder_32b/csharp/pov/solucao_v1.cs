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
            var nextNode = path[i];
            var nextTree = new Tree(nextNode, Reparent(FindNode(tree, nextNode), parent, nextNode).ToArray());
            current.Children.Add(nextTree);
            current = nextTree;
            parent = FindParent(tree, nextNode);
        }

        return newRoot;
    }

    private static List<string> GetPathTo(Tree tree, string from, string to)
    {
        var path = new List<string>();
        FindPath(tree, from, to, path);
        return path;
    }

    private static bool FindPath(Tree tree, string from, string to, List<string> path)
    {
        if (tree == null) return false;
        path.Add(tree.Value);
        if (tree.Value == to) return true;

        foreach (var child in tree.Children)
        {
            if (FindPath(child, from, to, path))
                return true;
        }

        path.RemoveAt(path.Count - 1);
        return false;
    }

    private static Tree FindParent(Tree tree, string value)
    {
        foreach (var child in tree.Children)
        {
            if (child.Value == value) return tree;
            var parent = FindParent(child, value);
            if (parent != null) return parent;
        }
        return null;
    }

    private static Tree FindNode(Tree tree, string value)
    {
        if (tree.Value == value) return tree;
        foreach (var child in tree.Children)
        {
            var found = FindNode(child, value);
            if (found != null) return found;
        }
        return null;
    }

    private static IEnumerable<Tree> Reparent(Tree tree, Tree parent, string from)
    {
        var newChildren = new List<Tree>();
        foreach (var child in tree.Children)
        {
            if (child.Value != parent?.Value)
            {
                newChildren.Add(new Tree(child.Value, Reparent(child, tree, from).ToArray()));
            }
        }
        return newChildren;
    }

    public static IEnumerable<string> PathTo(string from, string to, Tree tree)
    {
        var path = new List<string>();
        FindPath(tree, from, to, path);
        return path;
    }
}