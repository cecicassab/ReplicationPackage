public class BinTree
{
    public BinTree(int value, BinTree? left = null, BinTree? right = null)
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
    private readonly BinTree _tree;
    private readonly BinTree? _parent;
    private readonly bool _isLeftChild;

    private Zipper(BinTree tree, BinTree? parent, bool isLeftChild)
    {
        _tree = tree;
        _parent = parent;
        _isLeftChild = isLeftChild;
    }

    public int Value()
    {
        return _tree.Value;
    }

    public Zipper SetValue(int newValue)
    {
        return new Zipper(new BinTree(newValue, _tree.Left, _tree.Right), _parent, _isLeftChild);
    }

    public Zipper SetLeft(BinTree? binTree)
    {
        return new Zipper(new BinTree(_tree.Value, binTree, _tree.Right), _parent, _isLeftChild);
    }

    public Zipper SetRight(BinTree? binTree)
    {
        return new Zipper(new BinTree(_tree.Value, _tree.Left, binTree), _parent, _isLeftChild);
    }

    public Zipper? Left()
    {
        return _tree.Left != null ? new Zipper(_tree.Left, _tree, true) : null;
    }

    public Zipper? Right()
    {
        return _tree.Right != null ? new Zipper(_tree.Right, _tree, false) : null;
    }

    public Zipper? Up()
    {
        return _parent != null ? new Zipper(_parent, null, _isLeftChild) : null;
    }

    public BinTree ToTree()
    {
        return _tree;
    }

    public static Zipper FromTree(BinTree tree)
    {
        return new Zipper(tree, null, false);
    }
}