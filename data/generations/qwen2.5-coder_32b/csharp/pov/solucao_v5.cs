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
        if (tree.Value == from) return new Tree(from);

        foreach (var child in tree.Children)
        {
            var newTree = FromPov(child, from);
            if (newTree != null)
            {
                newTree.Children.Add(new Tree(tree.Value, tree.Children.Except(new[] { child }).ToArray()));
                return newTree;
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
        if (tree == null) return false;

        path.Add(tree.Value);

        if (tree.Value == from)
        {
            var tempPath = new List<string>(path);
            if (FindToPath(tree, to, tempPath))
            {
                path.Clear();
                path.AddRange(tempPath);
                return true;
            }
        }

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

    private static bool FindToPath(Tree tree, string to, List<string> path)
    {
        if (tree == null) return false;

        if (tree.Value == to) return true;

        foreach (var child in tree.Children)
        {
            if (FindToPath(child, to, path))
            {
                return true;
            }
        }

        path.RemoveAt(path.Count - 1);
        return false;
    }
}