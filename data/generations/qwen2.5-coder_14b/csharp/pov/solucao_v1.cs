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
        Tree foundNode = FindNode(tree, from);
        if (foundNode == null)
        {
            throw new ArgumentException("Node not found in the tree.");
        }

        return ReorientTree(foundNode);
    }

    private static Tree FindNode(Tree tree, string value)
    {
        if (tree.Value == value)
        {
            return tree;
        }

        foreach (var child in tree.Children)
        {
            Tree result = FindNode(child, value);
            if (result != null)
            {
                return result;
            }
        }

        return null;
    }

    private static Tree ReorientTree(Tree node)
    {
        Tree newRoot = new Tree(node.Value);
        ReorientSubtree(node, newRoot);
        return newRoot;
    }

    private static void ReorientSubtree(Tree original, Tree newParent)
    {
        foreach (var child in original.Children)
        {
            Tree newChild = new Tree(child.Value);
            newChild.Children.Add(newParent);
            ReorientSubtree(child, newChild);
            newParent.Children.Add(newChild);
        }
    }

    public static IEnumerable<string> PathTo(string from, string to, Tree tree)
    {
        Tree fromNode = FindNode(tree, from);
        Tree toNode = FindNode(tree, to);

        if (fromNode == null || toNode == null)
        {
            throw new ArgumentException("One or both nodes not found in the tree.");
        }

        List<string> pathFrom = GetPathToRoot(fromNode);
        List<string> pathTo = GetPathToRoot(toNode);

        int commonAncestorIndex = -1;
        for (int i = 0; i < pathFrom.Count && i < pathTo.Count; i++)
        {
            if (pathFrom[i] != pathTo[i])
            {
                break;
            }
            commonAncestorIndex = i;
        }

        List<string> path = pathFrom.GetRange(0, commonAncestorIndex + 1);
        path.AddRange(pathTo.GetRange(commonAncestorIndex + 1, pathTo.Count - commonAncestorIndex - 1));

        return path;
    }

    private static List<string> GetPathToRoot(Tree node)
    {
        List<string> path = new List<string>();
        while (node != null)
        {
            path.Insert(0, node.Value);
            node = node.Children.FirstOrDefault(c => c.Children.Contains(node));
        }
        return path;
    }
}