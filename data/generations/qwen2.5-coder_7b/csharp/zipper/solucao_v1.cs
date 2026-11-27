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
    private bool _isLeftChild;

    private Zipper(BinTree tree, BinTree? parent, BinTree? left, BinTree? right, bool isLeftChild)
    {
        _tree = tree;
        _parent = parent;
        _left = left;
        _right = right;
        _isLeftChild = isLeftChild;
    }

    public int Value()
    {
        return _tree.Value;
    }

    public Zipper SetValue(int newValue)
    {
        return new Zipper(new BinTree(newValue, _left, _right), _parent, _left, _right, _isLeftChild);
    }

    public Zipper SetLeft(BinTree? binTree)
    {
        return new Zipper(new BinTree(_tree.Value, binTree, _right), _parent, binTree, _right, _isLeftChild);
    }

    public Zipper SetRight(BinTree? binTree)
    {
        return new Zipper(new BinTree(_tree.Value, _left, binTree), _parent, _left, binTree, _isLeftChild);
    }

    public Zipper? Left()
    {
        if (_left == null) return null;
        return new Zipper(_left, _tree, null, null, true);
    }

    public Zipper? Right()
    {
        if (_right == null) return null;
        return new Zipper(_right, _tree, null, null, false);
    }

    public Zipper? Up()
    {
        if (_parent == null) return null;
        var parentChildren = _parent.Left == _tree ? new[] { _parent.Right } : new[] { _parent.Left, _parent.Right };
        var index = Array.IndexOf(parentChildren, _tree);
        var newLeft = index == 0 ? null : parentChildren[index - 1];
        var newRight = index == parentChildren.Length - 1 ? null : parentChildren[index + 1];
        return new Zipper(_parent, _parent.Parent, newLeft, newRight, _parent.Left == _tree);
    }

    public BinTree ToTree()
    {
        return _tree;
    }

    public static Zipper FromTree(BinTree tree)
    {
        return new Zipper(tree, null, null, null, false);
    }
}