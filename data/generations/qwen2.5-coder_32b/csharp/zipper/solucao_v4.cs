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
    private (Zipper? parent, bool isLeft)? _context;

    private Zipper(BinTree focus, (Zipper? parent, bool isLeft)? context)
    {
        _focus = focus;
        _context = context;
    }

    public int Value()
    {
        return _focus.Value;
    }

    public Zipper SetValue(int newValue)
    {
        var newFocus = new BinTree(newValue, _focus.Left, _focus.Right);
        return new Zipper(newFocus, _context);
    }

    public Zipper SetLeft(BinTree? binTree)
    {
        var newFocus = new BinTree(_focus.Value, binTree, _focus.Right);
        return new Zipper(newFocus, _context);
    }

    public Zipper SetRight(BinTree? binTree)
    {
        var newFocus = new BinTree(_focus.Value, _focus.Left, binTree);
        return new Zipper(newFocus, _context);
    }

    public Zipper? Left()
    {
        if (_focus.Left == null) return null;
        return new Zipper(_focus.Left, (this, true));
    }

    public Zipper? Right()
    {
        if (_focus.Right == null) return null;
        return new Zipper(_focus.Right, (this, false));
    }

    public Zipper? Up()
    {
        return _context?.parent;
    }

    public BinTree ToTree()
    {
        var zipper = this;
        while (zipper._context != null)
        {
            var (parent, isLeft) = zipper._context.Value;
            if (isLeft)
            {
                zipper = new Zipper(parent._focus.SetLeft(zipper._focus), parent._context);
            }
            else
            {
                zipper = new Zipper(parent._focus.SetRight(zipper._focus), parent._context);
            }
        }
        return zipper._focus;
    }

    public static Zipper FromTree(BinTree tree)
    {
        return new Zipper(tree, null);
    }
}