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
    private Stack<bool> _path = new Stack<bool>();

    public int Value()
    {
        return _focus!.Value;
    }

    public Zipper SetValue(int newValue)
    {
        _focus!.Value = newValue;
        return this;
    }

    public Zipper SetLeft(BinTree? binTree)
    {
        _focus!.Left = binTree;
        return this;
    }

    public Zipper SetRight(BinTree? binTree) 
    {
        _focus!.Right = binTree;
        return this;
    }

    public Zipper? Left()
    {
        if (_focus!.Left == null)
        {
            return null;
        }
        _path.Push(true);
        return new Zipper { _tree = _tree, _focus = _focus.Left, _path = new Stack<bool>(_path) };
    }

    public Zipper? Right()
    {
        if (_focus!.Right == null)
        {
            return null;
        }
        _path.Push(false);
        return new Zipper { _tree = _tree, _focus = _focus.Right, _path = new Stack<bool>(_path) };
    }

    public Zipper? Up()
    {
        if (_path.Count == 0)
        {
            return null;
        }
        bool wentLeft = _path.Pop();
        BinTree? parent = _tree;
        while (_path.Count > 0)
        {
            bool lastMove = _path.Pop();
            if (lastMove)
            {
                parent = parent!.Left;
            }
            else
            {
                parent = parent!.Right;
            }
        }
        return new Zipper { _tree = _tree, _focus = parent, _path = new Stack<bool>(_path) };
    }

    public BinTree ToTree()
    {
        return _tree;
    }

    public static Zipper FromTree(BinTree tree)
    {
        return new Zipper { _tree = tree, _focus = tree };
    }
}