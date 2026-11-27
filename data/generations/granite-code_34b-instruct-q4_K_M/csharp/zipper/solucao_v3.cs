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
    private BinTree? _focus;

    public int Value()
    {
        return _focus!.Value;
    }

    public Zipper SetValue(int newValue)
    {
        var newFocus = new BinTree(newValue, _focus.Left, _focus.Right);
        return new Zipper(_tree, newFocus);
    }

    public Zipper SetLeft(BinTree? binTree)
    {
        var newFocus = new BinTree(_focus!.Value, binTree, _focus.Right);
        return new Zipper(_tree, newFocus);
    }

    public Zipper SetRight(BinTree? binTree)
    {
        var newFocus = new BinTree(_focus!.Value, _focus.Left, binTree);
        return new Zipper(_tree, newFocus);
    }

    public Zipper? Left()
    {
        if (_focus!.Left != null)
        {
            var newFocus = _focus.Left;
            return new Zipper(_tree, newFocus);
        }
        return null;
    }

    public Zipper? Right()
    {
        if (_focus!.Right != null)
        {
            var newFocus = _focus.Right;
            return new Zipper(_tree, newFocus);
        }
        return null;
    }

    public Zipper? Up()
    {
        if (_focus == _tree)
        {
            return null;
        }
        var newFocus = _focus;
        return new Zipper(_tree, newFocus);
    }

    public BinTree ToTree()
    {
        return _tree;
    }

    public static Zipper FromTree(BinTree tree)
    {
        return new Zipper(tree, tree);
    }

    private Zipper(BinTree tree, BinTree focus)
    {
        _tree = tree;
        _focus = focus;
    }
}