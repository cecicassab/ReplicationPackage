To solve this problem, we need to implement a zipper data structure for a binary tree. The zipper allows us to navigate and modify the tree efficiently while maintaining the context of our current position within the tree. This approach is inspired by functional programming concepts where data structures are immutable, and each modification returns a new structure.

### Approach
The zipper is implemented using a class `Zipper` that keeps track of the current node and the path taken to reach it from the root. The path is maintained as a list of contexts, where each context contains the parent node and whether the current node is the left or right child of that parent.

1. **Binary Tree Structure**: The `BinTree` class represents the binary tree nodes. Each node has a value, a left child, and a right child. It also overrides `Equals` and `GetHashCode` to facilitate comparison.

2. **Zipper Class**: The `Zipper` class manages the current node and the path. It provides methods to move up, down (left or right), set the value of the current node, and set the left or right child. The `FromTree` method initializes the zipper from a given tree, starting at the root.

3. **Path Management**: The path is a list of `ParentContext` structs, each containing the parent node and a boolean indicating if the current node is the left child.

4. **Tree Reconstruction**: The `ToTree` method reconstructs the tree from the current node and the path, ensuring that each parent node is correctly linked to its children.

### Solution Code
```csharp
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

    public override bool Equals(object obj)
    {
        if (obj == null || GetType() != obj.GetType())
        {
            return false;
        }
        BinTree other = (BinTree)obj;
        return Value == other.Value &&
               Equals(Left, other.Left) &&
               Equals(Right, other.Right);
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int hash = 17;
            hash = hash * 23 + Value.GetHashCode();
            hash = hash * 23 + (Left != null ? Left.GetHashCode() : 0);
            hash = hash * 23 + (Right != null ? Right.GetHashCode() : 0);
            return hash;
        }
    }
}

public class Zipper
{
    private BinTree current;
    private List<ParentContext> path;

    private struct ParentContext
    {
        public BinTree Parent { get; }
        public bool IsLeft { get; }

        public ParentContext(BinTree parent, bool isLeft)
        {
            Parent = parent;
            IsLeft = isLeft;
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }
            ParentContext other = (ParentContext)obj;
            return Equals(Parent, other.Parent) &&
                   IsLeft == other.IsLeft;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + (Parent != null ? Parent.GetHashCode() : 0);
                hash = hash * 2