using System.Collections;
using System.Collections.Generic;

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

    public int Value { get; }

    public BinarySearchTree? Left { get; private set; }

    public BinarySearchTree? Right { get; private set; }

    public BinarySearchTree Add(int value)
    {
        if (value < Value)
        {
            if (Left == null)
            {
                Left = new BinarySearchTree(value);
            }
            else
            {
                Left = Left.Add(value);
            }
        }
        else if (value > Value)
        {
            if (Right == null)
            {
                Right = new BinarySearchTree(value);
            }
            else
            {
                Right = Right.Add(value);
            }
        }
        return this;
    }

    public IEnumerator<int> GetEnumerator()
    {
        var values = new List<int>();
        AddValues(values);
        return values.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private void AddValues(List<int> values)
    {
        if (Left != null)
        {
            Left.AddValues(values);
        }
        values.Add(Value);
        if (Right != null)
        {
            Right.AddValues(values);
        }
    }
}