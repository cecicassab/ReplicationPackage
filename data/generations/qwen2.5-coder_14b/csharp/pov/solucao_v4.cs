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
        ReorientTree(newRoot, null, newTree);
        return newTree;
    }

    private static Tree FindNode(Tree node, string value)
    {
        if (node.Value == value) return node;
        foreach (var child in node.Children)
        {
            Tree foundNode = FindNode(child, value);
            if (foundNode != null) return foundNode;
        }
        return null;
    }

    private static void ReorientTree(Tree oldNode, Tree oldParent, Tree newNode)
    {
        foreach (var child in oldNode.Children)
        {
            if (child != oldParent)
            {
                Tree newChild = new Tree(child.Value);
                newNode.Children.Add(newChild);
                ReorientTree(child, oldNode, newChild);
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

        if (pathFrom.Count > 0) return pathFrom;

        List<string> pathTo = new List<string>();
        FindPath(toNode, fromNode, pathTo);

        if (pathTo.Count > 0)
        {
            pathTo.Reverse();
            return pathTo;
        }

        return null;
    }

    private static bool FindPath(Tree current, Tree target, List<string> path)
    {
        if (current == null) return false;
        path.Add(current.Value);
        if (current.Value == target.Value) return true;
        foreach (var child in current.Children)
        {
            if (FindPath(child, target, path)) return true;
        }
        path.RemoveAt(path.Count - 1);
        return false;
    }
}