using System.Collections;
using System.Collections.Generic;

public class BinarySearchTree : IEnumerable<int>
{
    private int value;
    private BinarySearchTree? left;
    private BinarySearchTree? right;

    public BinarySearchTree(int value)
    {
        this.value = value;
        left = null;
        right = null;
    }

    public BinarySearchTree(IEnumerable<int> values)
    {
        if (values == null)
            throw new ArgumentNullException(nameof(values));

        if (!values.Any())
            throw new ArgumentException("The collection cannot be empty.", nameof(values));

        var enumerator = values.GetEnumerator();
        enumerator.MoveNext();
        this.value = enumerator.Current;
        left = null;
        right = null;

        while (enumerator.MoveNext())
        {
            Add(enumerator.Current);
        }
    }

    public int Value
    {
        get => value;
    }

    public BinarySearchTree? Left
    {
        get => left;
    }

    public BinarySearchTree? Right
    {
        get => right;
    }

    public BinarySearchTree Add(int value)
    {
        if (value <= this.Value)
        {
            if (left == null)
            {
                left = new BinarySearchTree(value);
            }
            else
            {
                left = left.Add(value);
            }
        }
        else
        {
            if (right == null)
            {
                right = new BinarySearchTree(value);
            }
            else
            {
                right = right.Add(value);
            }
        }

        return this;
    }

    public IEnumerator<int> GetEnumerator()
    {
        if (Left != null)
        {
            foreach (int item in Left)
            {
                yield return item;
            }
        }

        yield return Value;

        if (Right != null)
        {
            foreach (int item in Right)
            {
                yield return item;
            }
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}