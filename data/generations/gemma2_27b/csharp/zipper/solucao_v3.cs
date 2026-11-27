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
    private Zipper? parent;
    private bool isLeftChild;

    public Zipper(BinTree? focus)
    {
        this.focus = focus;
    }

    public int Value()
    {
        return focus.Value;
    }

    public Zipper SetValue(int newValue)
    {
        return new Zipper(new BinTree(newValue, focus.Left, focus.Right)) { parent = parent, isLeftChild = isLeftChild };
    }

    public Zipper SetLeft(BinTree? binTree)
    {
        return new Zipper(new BinTree(focus.Value, binTree, focus.Right)) { parent = parent, isLeftChild = isLeftChild };
    }

    public Zipper SetRight(BinTree? binTree) 
    {
        return new Zipper(new BinTree(focus.Value, focus.Left, binTree)) { parent = parent, isLeftChild = isLeftChild };
    }

    public Zipper? Left()
    {
        if (focus.Left != null)
        {
            return new Zipper(focus.Left) { parent = this, isLeftChild = true };
        }
        return null;
    }

    public Zipper? Right()
    {
        if (focus.Right != null)
        {
            return new Zipper(focus.Right) { parent = this, isLeftChild = false };
        }
        return null;
    }

    public Zipper? Up()
    {
        if (parent != null)
        {
            return new Zipper(parent.focus) { parent = parent.parent, isLeftChild = parent.isLeftChild };
        }
        return null;
    }

    public BinTree ToTree()
    {
        Zipper current = this;
        BinTree tree = current.focus;
        while (current.parent != null)
        {
            if (current.isLeftChild)
            {
                current.parent.focus = new BinTree(current.parent.focus.Value, tree, current.parent.focus.Right);
            }
            else
            {
                current.parent.focus = new BinTree(current.parent.focus.Value, current.parent.focus.Left, tree);
            }
            tree = current.parent.focus;
            current = current.parent;
        }
        return tree;
    }

    public static Zipper FromTree(BinTree tree)
    {
        return new Zipper(tree);
    }
}