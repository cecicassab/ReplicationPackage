using System.Collections;

public class BinarySearchTree : IEnumerable<int>
{
    public BinarySearchTree(int value)
    {
        Value = value;
    }

    public BinarySearchTree(IEnumerable<int> values)
    {
        foreach (var value in values)
        {
            Add(value);
        }
    }

    public int Value { get; private set; }

    public BinarySearchTree? Left { get; private set; }

    public BinarySearchTree? Right { get; private set; }

    public BinarySearchTree Add(int value)
    {
        if (value < Value)
        {
            Left = Left ?? new BinarySearchTree(value);
            Left.Add(value);
        }
        else
        {
            Right = Right ?? new BinarySearchTree(value);
            Right.Add(value);
        }

        return this;
    }

    public IEnumerator<int> GetEnumerator()
    {
        if (Left != null)
        {
            foreach (var value in Left)
            {
                yield return value;
            }
        }

        yield return Value;

        if (Right != null)
        {
            foreach (var value in Right)
            {
                yield return value;
            }
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}