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
    private readonly BinTree? _tree;
    private readonly BinTree? _focus;
    private readonly Zipper? _parent;
    private readonly bool _isLeftChild;

    private Zipper(BinTree? tree, BinTree? focus, Zipper? parent, bool isLeftChild)
    {
        _tree = tree;
        _focus = focus;
        _parent = parent;
        _isLeftChild = isLeftChild;
    }

    public int Value()
    {
        return _focus?.Value ?? throw new InvalidOperationException("Focus is null.");
    }

    public Zipper SetValue(int newValue)
    {
        var newFocus = new BinTree(newValue, _focus?.Left, _focus?.Right);
        return new Zipper(_tree, newFocus, _parent, _isLeftChild);
    }

    public Zipper SetLeft(BinTree? binTree)
    {
        var newFocus = new BinTree(_focus?.Value ?? 0, binTree, _focus?.Right);
        return new Zipper(_tree, newFocus, _parent, _isLeftChild);
    }

    public Zipper SetRight(BinTree? binTree)
    {
        var newFocus = new BinTree(_focus?.Value ?? 0, _focus?.Left, binTree);
        return new Zipper(_tree, newFocus, _parent, _isLeftChild);
    }

    public Zipper? Left()
    {
        return _focus?.Left != null ? new Zipper(_tree, _focus?.Left, this, true) : null;
    }

    public Zipper? Right()
    {
        return _focus?.Right != null ? new Zipper(_tree, _focus?.Right, this, false) : null;
    }

    public Zipper? Up()
    {
        return _parent;
    }

    public BinTree ToTree()
    {
        if (_focus == null)
        {
            throw new InvalidOperationException("Focus is null.");
        }

        var newFocus = new BinTree(_focus.Value, _focus.Left, _focus.Right);
        if (_parent == null)
        {
            return newFocus;
        }

        var parentFocus = new BinTree(_parent._focus.Value, _isLeftChild ? newFocus : _parent._focus.Left, !_isLeftChild ? newFocus : _parent._focus.Right);
        return _parent.ToTree();
    }

    public static Zipper FromTree(BinTree tree)
    {
        return new Zipper(tree, tree, null, true);
    }
}