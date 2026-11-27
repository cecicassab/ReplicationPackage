using System.Collections;
using System.Collections.Generic;

public class BinarySearchTree : IEnumerable<int>
{
    private int _value;
    private BinarySearchTree? _left;
    private BinarySearchTree? _right;

    public BinarySearchTree(int value)
    {
        _value = value;
        _left = null;
        _right = null;
    }

    public BinarySearchTree(IEnumerable<int> values)
    {
        if (values == null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        var enumerator = values.GetEnumerator();
        if (!enumerator.MoveNext())
        {
            throw new ArgumentException("Values cannot be empty.");
        }

        _value = enumerator.Current;
        _left = null;
        _right = null;

        while (enumerator.MoveNext())
        {
            Add(enumerator.Current);
        }
    }

    public int Value
    {
        get { return _value; }
    }

    public BinarySearchTree? Left
    {
        get { return _left; }
    }

    public BinarySearchTree? Right
    {
        get { return _right; }
    }

    public BinarySearchTree Add(int value)
    {
        if (value <= _value)
        {
            if (_left == null)
            {
                _left = new BinarySearchTree(value);
            }
            else
            {
                _left.Add(value);
            }
        }
        else
        {
            if (_right == null)
            {
                _right = new BinarySearchTree(value);
            }
            else
            {
                _right.Add(value);
            }
        }

        return this;
    }

    public IEnumerator<int> GetEnumerator()
    {
        if (_left != null)
        {
            foreach (var value in _left)
            {
                yield return value;
            }
        }

        yield return _value;

        if (_right != null)
        {
            foreach (var value in _right)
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