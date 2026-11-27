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
        var node = FindNode(tree, from);
        if (node == null)
        {
            throw new ArgumentException("Node not found in the tree.");
        }

        return ReorientTree(node);
    }

    private static Tree FindNode(Tree tree, string value)
    {
        if (tree.Value == value)
        {
            return tree;
        }

        foreach (var child in tree.Children)
        {
            var result = FindNode(child, value);
            if (result != null)
            {
                return result;
            }
        }

        return null;
    }

    private static Tree ReorientTree(Tree node)
    {
        var newTree = new Tree(node.Value);
        ReorientSubtree(node, newTree);
        return newTree;
    }

    private static void ReorientSubtree(Tree original, Tree newTree)
    {
        foreach (var child in original.Children)
        {
            var newChild = new Tree(child.Value);
            newChild.Children.Add(new Tree(original.Value));
            ReorientSubtree(child, newChild);
            newTree.Children.Add(newChild);
        }
    }

    public static IEnumerable<string> PathTo(string from, string to, Tree tree)
    {
        var pathFromRoot = FindPath(tree, from, to);
        if (pathFromRoot == null)
        {
            throw new ArgumentException("Path not found.");
        }

        return pathFromRoot.Reverse();
    }

    private static List<string> FindPath(Tree tree, string from, string to)
    {
        if (tree.Value == from)
        {
            return new List<string> { from };
        }

        foreach (var child in tree.Children)
        {
            var path = FindPath(child, from, to);
            if (path != null)
            {
                path.Add(tree.Value);
                return path;
            }
        }

        return null;
    }
}