using System;
using System.Collections.Generic;
using System.Linq;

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
        if (tree.Value == from)
            return tree;

        var children = tree.Children
            .Select(child => FromPov(child, from))
            .Where(child => child != null)
            .ToArray();

        return children.Any() ? new Tree(tree.Value, children) : null;
    }

    public static IEnumerable<string> PathTo(string from, string to, Tree tree)
    {
        if (tree.Value == from)
            return new[] { from };

        return tree.Children
            .SelectMany(child => PathTo(from, to, child))
            .Where(path => path != null)
            .DefaultIfEmpty(null)
            .Append(tree.Value);
    }
}