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

        BinTree tree = (BinTree)obj;
        return Value == tree.Value &&
               EqualityComparer<BinTree?>.Default.Equals(Left, tree.Left) &&
               EqualityComparer<BinTree?>.Default.Equals(Right, tree.Right);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Value, Left, Right);
    }
}

public class Zipper
{
    private readonly BinTree _tree;
    private readonly BinTree? _parent;
    private readonly BinTree? _left;
    private readonly BinTree? _right;

    private Zipper(BinTree tree, BinTree? parent, BinTree? left, BinTree? right)
    {
        _tree = tree;
        _parent = parent;
        _left = left;
        _right = right;
    }

    public int Value()
    {
        return _tree.Value;
    }

    public Zipper SetValue(int newValue)
    {
        return new Zipper(new BinTree(newValue, _tree.Left, _tree.Right), _parent, _left, _right);
    }

    public Zipper SetLeft(BinTree? binTree)
    {
        return new Zipper(new BinTree(_tree.Value, binTree, _tree.Right), _parent, binTree, _tree.Right);
    }

    public Zipper SetRight(BinTree? binTree)
    {
        return new Zipper(new BinTree(_tree.Value, _tree.Left, binTree), _parent, _tree.Left, binTree);
    }

    public Zipper? Left()
    {
        return _left == null ? null : new Zipper(_left, _tree, null, _tree.Right);
    }

    public Zipper? Right()
    {
        return _right == null ? null : new Zipper(_right, _tree, _tree.Left, null);
    }

    public Zipper? Up()
    {
        return _parent == null ? null : new Zipper(_parent, null, _parent.Left, _parent.Right);
    }

    public BinTree ToTree()
    {
        return _tree;
    }

    public static Zipper FromTree(BinTree tree)
    {
        return new Zipper(tree, null, null, null);
    }
}