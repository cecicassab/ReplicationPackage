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
        Tree newRoot = FindNode(tree, from);
        if (newRoot == null) return null;

        Tree newTree = new Tree(newRoot.Value);
        ReorientTree(newRoot, newTree, null);
        return newTree;
    }

    private static Tree FindNode(Tree tree, string value)
    {
        if (tree.Value == value) return tree;
        foreach (var child in tree.Children)
        {
            Tree result = FindNode(child, value);
            if (result != null) return result;
        }
        return null;
    }

    private static void ReorientTree(Tree oldNode, Tree newNode, Tree parent)
    {
        if (parent != null)
        {
            newNode.Children.Add(parent);
        }
        foreach (var child in oldNode.Children)
        {
            if (child.Value != newNode.Value)
            {
                ReorientTree(child, newNode, oldNode);
            }
        }
    }

    public static IEnumerable<string> PathTo(string from, string to, Tree tree)
    {
        Tree fromNode = FindNode(tree, from);
        Tree toNode = FindNode(tree, to);
        if (fromNode == null || toNode == null) return null;

        List<string> pathFrom = new List<string>();
        FindPath(fromNode, toNode, pathFrom);

        if (pathFrom.Count > 0)
        {
            return pathFrom;
        }

        List<string> pathTo = new List<string>();
        FindPath(toNode, fromNode, pathTo);

        if (pathTo.Count > 0)
        {
            pathTo.Reverse();
            return pathTo;
        }

        return null;
    }

    private static bool FindPath(Tree start, Tree end, List<string> path)
    {
        if (start == null) return false;
        path.Add(start.Value);
        if (start.Value == end.Value) return true;
        foreach (var child in start.Children)
        {
            if (FindPath(child, end, path)) return true;
        }
        path.RemoveAt(path.Count - 1);
        return false;
    }
}