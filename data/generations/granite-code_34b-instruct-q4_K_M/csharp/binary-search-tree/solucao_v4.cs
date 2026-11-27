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
        if (Left != null)
        {
            foreach (var item in Left)
            {
                yield return item;
            }
        }

        yield return Value;

        if (Right != null)
        {
            foreach (var item in Right)
            {
                yield return item;
            }
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}