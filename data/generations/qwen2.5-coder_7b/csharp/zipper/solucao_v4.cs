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
    private BinTree? _tree;
    private BinTree? _focus;
    private BinTree? _parent;
    private List<BinTree?> _children;
    private int _index;

    public Zipper(BinTree? tree, BinTree? focus, BinTree? parent, List<BinTree?> children, int index)
    {
        _tree = tree;
        _focus = focus;
        _parent = parent;
        _children = children;
        _index = index;
    }

    public static Zipper FromTree(BinTree tree)
    {
        return new Zipper(tree, tree, null, new List<BinTree?>(), 0);
    }

    public int Value()
    {
        return _focus?.Value ?? throw new InvalidOperationException("Focus is null");
    }

    public Zipper SetValue(int newValue)
    {
        var newFocus = new BinTree(newValue, _focus?.Left, _focus?.Right);
        return new Zipper(_tree, newFocus, _parent, _children, _index);
    }

    public Zipper SetLeft(BinTree? binTree)
    {
        var newFocus = new BinTree(_focus?.Value ?? throw new InvalidOperationException("Focus is null"), binTree, _focus?.Right);
        return new Zipper(_tree, newFocus, _parent, _children, _index);
    }

    public Zipper SetRight(BinTree? binTree)
    {
        var newFocus = new BinTree(_focus?.Value ?? throw new InvalidOperationException("Focus is null"), _focus?.Left, binTree);
        return new Zipper(_tree, newFocus, _parent, _children, _index);
    }

    public Zipper? Left()
    {
        if (_index > 0)
        {
            var newChildren = new List<BinTree?>(_children);
            newChildren[_index] = _children[_index - 1];
            return new Zipper(_tree, _children[_index - 1], _focus, newChildren, _index - 1);
        }
        return null;
    }

    public Zipper? Right()
    {
        if (_index < _children.Count - 1)
        {
            var newChildren = new List<BinTree?>(_children);
            newChildren[_index] = _children[_index + 1];
            return new Zipper(_tree, _children[_index + 1], _focus, newChildren, _index + 1);
        }
        return null;
    }

    public Zipper? Up()
    {
        if (_parent != null)
        {
            var newChildren = new List<BinTree?>(_parent.Left == _focus ? new BinTree(_parent.Value, _parent.Left, null) : new BinTree(_parent.Value, null, _parent.Right));
            newChildren[_parent.Left == _focus ? 0 : 1] = _parent;
            return new Zipper(_tree, _parent, null, newChildren, 0);
        }
        return null;
    }

    public BinTree ToTree()
    {
        return _tree;
    }
}