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
    private BinTree _binTree;
    private BinTree? _focus;

    private Zipper(BinTree binTree, BinTree? focus)
    {
        _binTree = binTree;
        _focus = focus;
    }

    public int Value()
    {
        return _focus!.Value;
    }

    public Zipper SetValue(int newValue)
    {
        return new Zipper(_binTree, new BinTree(newValue, _focus!.Left, _focus.Right));
    }

    public Zipper SetLeft(BinTree? binTree)
    {
        return new Zipper(_binTree, new BinTree(_focus!.Value, binTree, _focus.Right));
    }

    public Zipper SetRight(BinTree? binTree)
    {
        return new Zipper(_binTree, new BinTree(_focus!.Value, _focus.Left, binTree));
    }

    public Zipper? Left()
    {
        return _focus!.Left != null ? new Zipper(_binTree, _focus.Left) : null;
    }

    public Zipper? Right()
    {
        return _focus!.Right != null ? new Zipper(_binTree, _focus.Right) : null;
    }

    public Zipper? Up()
    {
        if (_focus == _binTree)
        {
            return null;
        }

        var parent = _binTree;
        var child = _focus;
        while (parent != null && parent.Left != child && parent.Right != child)
        {
            if (parent.Left == null)
            {
                child = parent;
                parent = parent.Right;
            }
            else
            {
                child = parent;
                parent = parent.Left;
            }
        }

        return new Zipper(_binTree, parent);
    }

    public BinTree ToTree()
    {
        return _binTree;
    }

    public static Zipper FromTree(BinTree tree)
    {
        return new Zipper(tree, tree);
    }
}