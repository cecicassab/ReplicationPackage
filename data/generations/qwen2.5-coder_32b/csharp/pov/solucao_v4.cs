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
        var path = GetPathTo(tree, tree, from).Reverse().ToList();

        for (int i = 1; i < path.Count; i++)
        {
            var nextNode = path[i];
            var originalNode = FindNode(tree, nextNode);
            var newChildren = Reparent(originalNode, parent, nextNode).ToArray();
            current.Children.Add(new Tree(nextNode, newChildren));
            current = current.Children.Last();
            parent = originalNode;
        }

        return newRoot;
    }

    private static IEnumerable<Tree> Reparent(Tree node, Tree parent, string from)
    {
        return node.Children.Where(c => c != parent).Select(c => new Tree(c.Value, Reparent(c, node, from).ToArray()));
    }

    private static Tree FindParent(Tree tree, string value)
    {
        if (tree == null) return null;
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
        if (tree == null) return null;
        if (tree.Value == value) return tree;
        foreach (var child in tree.Children)
        {
            var result = FindNode(child, value);
            if (result != null) return result;
        }
        return null;
    }

    private static IEnumerable<string> GetPathTo(Tree tree, Tree current, string target)
    {
        if (current.Value == target) return new List<string> { target };

        foreach (var child in current.Children)
        {
            var path = GetPathTo(tree, child, target);
            if (path != null)
            {
                return new List<string> { current.Value }.Concat(path);
            }
        }

        return null;
    }

    public static IEnumerable<string> PathTo(string from, string to, Tree tree)
    {
        var fromNode = FindNode(tree, from);
        if (fromNode == null) return Enumerable.Empty<string>();

        var path = GetPathTo(tree, fromNode, to);
        return path ?? Enumerable.Empty<string>();
    }
}