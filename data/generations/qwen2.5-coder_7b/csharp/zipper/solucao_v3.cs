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
}

public class Zipper
{
    private BinTree _tree;
    private BinTree? _parent;
    private BinTree? _left;
    private BinTree? _right;
    private bool _isLeft;

    public Zipper(BinTree tree, BinTree? parent = null, BinTree? left = null, BinTree? right = null, bool isLeft = false)
    {
        _tree = tree;
        _parent = parent;
        _left = left;
        _right = right;
        _isLeft = isLeft;
    }

    public int Value()
    {
        return _tree.Value;
    }

    public Zipper SetValue(int newValue)
    {
        return new Zipper(new BinTree(newValue, _left, _right), _parent, _left, _right, _isLeft);
    }

    public Zipper SetLeft(BinTree? binTree)
    {
        return new Zipper(_tree, _parent, binTree, _right, _isLeft);
    }

    public Zipper SetRight(BinTree? binTree)
    {
        return new Zipper(_tree, _parent, _left, binTree, _isLeft);
    }

    public Zipper? Left()
    {
        if (_left == null)
        {
            return null;
        }
        return new Zipper(_left, _tree, null, null, true);
    }

    public Zipper? Right()
    {
        if (_right == null)
        {
            return null;
        }
        return new Zipper(_right, _tree, null, null, false);
    }

    public Zipper? Up()
    {
        if (_parent == null)
        {
            return null;
        }
        var parentLeft = _parent.Left;
        var parentRight = _parent.Right;
        if (parentLeft == _tree)
        {
            return new Zipper(_parent, _parent.Parent, parentLeft, parentRight, true);
        }
        else
        {
            return new Zipper(_parent, _parent.Parent, parentLeft, parentRight, false);
        }
    }

    public BinTree ToTree()
    {
        var left = _left == null ? null : _left.ToTree();
        var right = _right == null ? null : _right.ToTree();
        return new BinTree(_tree.Value, left, right);
    }

    public static Zipper FromTree(BinTree tree)
    {
        return new Zipper(tree);
    }
}