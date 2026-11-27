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

    public Zipper(BinTree tree)
    {
        _tree = tree;
        _parent = null;
        _left = null;
        _right = null;
        _isLeft = false;
    }

    public int Value()
    {
        return _tree.Value;
    }

    public Zipper SetValue(int newValue)
    {
        return new Zipper(new BinTree(newValue, _left, _right));
    }

    public Zipper SetLeft(BinTree? binTree)
    {
        return new Zipper(new BinTree(_tree.Value, binTree, _right));
    }

    public Zipper SetRight(BinTree? binTree)
    {
        return new Zipper(new BinTree(_tree.Value, _left, binTree));
    }

    public Zipper? Left()
    {
        if (_left == null)
        {
            return null;
        }

        var newZipper = new Zipper(_left);
        newZipper._parent = _tree;
        newZipper._left = _left.Left;
        newZipper._right = _left.Right;
        newZipper._isLeft = true;
        return newZipper;
    }

    public Zipper? Right()
    {
        if (_right == null)
        {
            return null;
        }

        var newZipper = new Zipper(_right);
        newZipper._parent = _tree;
        newZipper._left = _right.Left;
        newZipper._right = _right.Right;
        newZipper._isLeft = false;
        return newZipper;
    }

    public Zipper? Up()
    {
        if (_parent == null)
        {
            return null;
        }

        var newZipper = new Zipper(_parent);
        if (_isLeft)
        {
            newZipper._right = _tree;
        }
        else
        {
            newZipper._left = _tree;
        }
        return newZipper;
    }

    public BinTree ToTree()
    {
        return _tree;
    }

    public static Zipper FromTree(BinTree tree)
    {
        return new Zipper(tree);
    }
}