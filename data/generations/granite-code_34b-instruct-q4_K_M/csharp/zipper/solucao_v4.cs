public class BinTree
{
    public BinTree(int value, BinTree? left, BinTree? right)
    {
        Value = value;
        Left = left;
        Right = right;
    }

    public int Value { get; }
    public BinTree? Left { get; }
    public BinTree? Right { get; }

    public override bool Equals(object? obj)
    {
        if (obj == null || GetType() != obj.GetType())
        {
            return false;
        }

        var tree = (BinTree)obj;
        return Value == tree.Value &&
               EqualityComparer<BinTree?>.Default.Equals(Left, tree.Left) &&
               EqualityComparer<BinTree?>.Default.Equals(Right, tree.Right);
    }

    public override int GetHashCode()
    {
        var hashCode = -1634659271;
        hashCode = hashCode * -1521134295 + Value.GetHashCode();
        hashCode = hashCode * -1521134295 + EqualityComparer<BinTree?>.Default.GetHashCode(Left);
        hashCode = hashCode * -1521134295 + EqualityComparer<BinTree?>.Default.GetHashCode(Right);
        return hashCode;
    }
}

public class Zipper
{
    private BinTree _tree;
    private BinTree? _focus;

    private Zipper(BinTree tree, BinTree? focus)
    {
        _tree = tree;
        _focus = focus;
    }

    public int Value()
    {
        return _focus!.Value;
    }

    public Zipper SetValue(int newValue)
    {
        return new Zipper(_tree, new BinTree(newValue, _focus.Left, _focus.Right));
    }

    public Zipper SetLeft(BinTree? binTree)
    {
        return new Zipper(_tree, new BinTree(_focus!.Value, binTree, _focus.Right));
    }

    public Zipper SetRight(BinTree? binTree)
    {
        return new Zipper(_tree, new BinTree(_focus!.Value, _focus.Left, binTree));
    }

    public Zipper? Left()
    {
        return _focus!.Left == null ? null : new Zipper(_tree, _focus.Left);
    }

    public Zipper? Right()
    {
        return _focus!.Right == null ? null : new Zipper(_tree, _focus.Right);
    }

    public Zipper? Up()
    {
        if (_focus == _tree)
        {
            return null;
        }

        var parent = FindParent(_tree, _focus!);
        return new Zipper(_tree, parent);
    }

    public BinTree ToTree()
    {
        return _tree;
    }

    public static Zipper FromTree(BinTree tree)
    {
        return new Zipper(tree, tree);
    }

    private BinTree? FindParent(BinTree tree, BinTree node)
    {
        if (tree.Left != null && tree.Left.Equals(node))
        {
            return tree;
        }

        if (tree.Right != null && tree.Right.Equals(node))
        {
            return tree;
        }

        if (tree.Left != null)
        {
            var result = FindParent(tree.Left, node);
            if (result != null)
            {
                return result;
            }
        }

        if (tree.Right != null)
        {
            var result = FindParent(tree.Right, node);
            if (result != null)
            {
                return result;
            }
        }

        return null;
    }
}