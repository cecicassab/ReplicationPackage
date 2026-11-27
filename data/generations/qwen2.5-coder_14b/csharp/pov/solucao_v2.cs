using System;
using System.Collections.Generic;
using System.Linq;

public class Tree
{
    public string Value { get; private set; }
    public List<Tree> Children { get; private set; }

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
        if (tree == null) return null;
        if (tree.Value == from) return tree;

        foreach (var child in tree.Children)
        {
            var result = FromPov(child, from);
            if (result != null)
            {
                result.Children.Add(new Tree(tree.Value, tree.Children.Except(new[] { child }).ToArray()));
                return result;
            }
        }

        return null;
    }

    public static IEnumerable<string> PathTo(string from, string to, Tree tree)
    {
        if (tree == null) return null;
        if (tree.Value == from) return FindPathTo(tree, to);

        foreach (var child in tree.Children)
        {
            var path = PathTo(from, to, child);
            if (path != null)
            {
                path.Prepend(tree.Value);
                return path;
            }
        }

        return null;
    }

    private static IEnumerable<string> FindPathTo(Tree tree, string to)
    {
        if (tree == null) return null;
        if (tree.Value == to) return new List<string> { to };

        foreach (var child in tree.Children)
        {
            var path = FindPathTo(child, to);
            if (path != null)
            {
                path.Prepend(tree.Value);
                return path;
            }
        }

        return null;
    }
}