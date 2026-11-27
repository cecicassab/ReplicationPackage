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
        using (var enumerator = values.GetEnumerator())
        {
            if (enumerator.MoveNext())
            {
                _value = enumerator.Current;
                while (enumerator.MoveNext())
                {
                    Add(enumerator.Current);
                }
            }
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
        var stack = new Stack<BinarySearchTree>();
        var current = this;
        while (stack.Count > 0 || current != null)
        {
            while (current != null)
            {
                stack.Push(current);
                current = current._left;
            }
            current = stack.Pop();
            yield return current._value;
            current = current._right;
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}