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
    private BinTree? focus;
    private Stack<BinTree?> path;

    public Zipper(BinTree? focus, Stack<BinTree?> path)
    {
        this.focus = focus;
        this.path = path;
    }

    public int Value()
    {
        return focus.Value;
    }

    public Zipper SetValue(int newValue)
    {
        return new Zipper(new BinTree(newValue, focus.Left, focus.Right), path);
    }

    public Zipper SetLeft(BinTree? binTree)
    {
        return new Zipper(new BinTree(focus.Value, binTree, focus.Right), path);
    }

    public Zipper SetRight(BinTree? binTree) 
    {
        return new Zipper(new BinTree(focus.Value, focus.Left, binTree), path);
    }

    public Zipper? Left()
    {
        if (focus.Left != null)
        {
            path.Push(focus);
            return new Zipper(focus.Left, new Stack<BinTree?>(path));
        }
        return null;
    }

    public Zipper? Right()
    {
        if (focus.Right != null)
        {
            path.Push(focus);
            return new Zipper(focus.Right, new Stack<BinTree?>(path));
        }
        return null;
    }

    public Zipper? Up()
    {
        if (path.Count > 0)
        {
            BinTree? parent = path.Pop();
            if (parent.Left != null && parent.Left.Equals(focus))
            {
                return new Zipper(parent, path);
            }
            else
            {
                return new Zipper(parent, path);
            }
        }
        return null;
    }

    public BinTree ToTree()
    {
        BinTree current = focus;
        Stack<BinTree?> reversedPath = new Stack<BinTree?>(path.Reverse());
        while (reversedPath.Count > 0)
        {
            BinTree? parent = reversedPath.Pop();
            if (parent.Left == null)
            {
                parent.Left = current;
            }
            else
            {
                parent.Right = current;
            }
            current = parent;
        }
        return current;
    }

    public static Zipper FromTree(BinTree tree)
    {
        return new Zipper(tree, new Stack<BinTree?>());
    }
}