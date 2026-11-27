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
    private BinTree? tree;
    private Zipper? parent;
    private bool isLeftChild;

    public Zipper(BinTree? tree)
    {
        this.tree = tree;
    }

    public int Value()
    {
        return tree.Value;
    }

    public Zipper SetValue(int newValue)
    {
        tree = new BinTree(newValue, tree.Left, tree.Right);
        return this;
    }

    public Zipper SetLeft(BinTree? binTree)
    {
        tree = new BinTree(tree.Value, binTree, tree.Right);
        return this;
    }

    public Zipper SetRight(BinTree? binTree) 
    {
        tree = new BinTree(tree.Value, tree.Left, binTree);
        return this;
    }

    public Zipper? Left()
    {
        if (tree.Left != null)
        {
            return new Zipper(tree.Left) { parent = this, isLeftChild = true };
        }
        return null;
    }

    public Zipper? Right()
    {
        if (tree.Right != null)
        {
            return new Zipper(tree.Right) { parent = this, isLeftChild = false };
        }
        return null;
    }

    public Zipper? Up()
    {
        if (parent != null)
        {
            return parent.isLeftChild ? parent.SetLeft(tree) : parent.SetRight(tree);
        }
        return null;
    }

    public BinTree ToTree()
    {
        return tree;
    }

    public static Zipper FromTree(BinTree tree)
    {
        return new Zipper(tree);
    }
}