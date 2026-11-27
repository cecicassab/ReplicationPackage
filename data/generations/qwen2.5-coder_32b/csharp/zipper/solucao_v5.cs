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
    private BinTree _focus;
    private (BinTree Node, string Direction)? _parent;

    private Zipper(BinTree focus, (BinTree Node, string Direction)? parent)
    {
        _focus = focus;
        _parent = parent;
    }

    public int Value()
    {
        return _focus.Value;
    }

    public Zipper SetValue(int newValue)
    {
        var newFocus = new BinTree(newValue, _focus.Left, _focus.Right);
        return new Zipper(newFocus, _parent);
    }

    public Zipper SetLeft(BinTree? binTree)
    {
        var newFocus = new BinTree(_focus.Value, binTree, _focus.Right);
        return new Zipper(newFocus, _parent);
    }

    public Zipper SetRight(BinTree? binTree)
    {
        var newFocus = new BinTree(_focus.Value, _focus.Left, binTree);
        return new Zipper(newFocus, _parent);
    }

    public Zipper? Left()
    {
        if (_focus.Left == null) return null;
        return new Zipper(_focus.Left, (_focus, "left"));
    }

    public Zipper? Right()
    {
        if (_focus.Right == null) return null;
        return new Zipper(_focus.Right, (_focus, "right"));
    }

    public Zipper? Up()
    {
        if (_parent == null) return null;
        return new Zipper(_parent.Value.Node, _parent.Value.Node._parent);
    }

    public BinTree ToTree()
    {
        var current = this;
        while (current._parent != null)
        {
            var parent = current._parent.Value;
            if (parent.Direction == "left")
            {
                current = new Zipper(new BinTree(parent.Node.Value, current._focus, parent.Node.Right), parent.Node._parent);
            }
            else
            {
                current = new Zipper(new BinTree(parent.Node.Value, parent.Node.Left, current._focus), parent.Node._parent);
            }
        }
        return current._focus;
    }

    public static Zipper FromTree(BinTree tree)
    {
        return new Zipper(tree, null);
    }
}