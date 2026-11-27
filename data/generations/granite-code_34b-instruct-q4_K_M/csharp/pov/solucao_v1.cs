using System;
using System.Collections.Generic;
using System.Linq;

public class Tree
{
    public string Value { get; }
    public IEnumerable<Tree> Children { get; }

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
        var (newRoot, _) = Reparent(tree, from);
        return newRoot;
    }

    public static IEnumerable<string> PathTo(string from, string to, Tree tree)
    {
        var (newRoot, nodeMap) = Reparent(tree, from);
        var newFrom = nodeMap[from];
        var newTo = nodeMap[to];
        return Path(newFrom, newTo);
    }

    private static (Tree, Dictionary<string, Tree>) Reparent(Tree tree, string from)
    {
        var nodeMap = new Dictionary<string, Tree>();
        var newRoot = Reparent(tree, from, nodeMap);
        return (newRoot, nodeMap);
    }

    private static Tree Reparent(Tree tree, string from, Dictionary<string, Tree> nodeMap)
    {
        if (tree.Value == from)
        {
            nodeMap[from] = tree;
            return new Tree(from, tree.Children.Select(child => Reparent(child, from, nodeMap)));
        }

        nodeMap[tree.Value] = tree;
        return new Tree(tree.Value, tree.Children.Select(child => Reparent(child, from, nodeMap)));
    }

    private static IEnumerable<string> Path(Tree from, Tree to)
    {
        if (from == to)
            return new[] { from.Value };

        return Path(from, to.Children.First(child => child.Value != from.Value))
            .Concat(new[] { to.Value });
    }
}