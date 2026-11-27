using System.Collections;

public class BinarySearchTree : IEnumerable<int>
{
    private class Node
    {
        public int Value { get; set; }
        public Node? Left { get; set; }
        public Node? Right { get; set; }

        public Node(int value)
        {
            Value = value;
        }
    }

    private Node? _root;

    public BinarySearchTree(int value)
    {
        _root = new Node(value);
    }

    public BinarySearchTree(IEnumerable<int> values)
    {
        foreach (var value in values)
        {
            Add(value);
        }
    }

    public int Value
    {
        get
        {
            if (_root == null)
            {
                throw new InvalidOperationException("The tree is empty.");
            }
            return _root.Value;
        }
    }

    public BinarySearchTree? Left
    {
        get
        {
            if (_root?.Left == null)
            {
                return null;
            }
            return new BinarySearchTree(_root.Left.Value) { _root = _root.Left };
        }
    }

    public BinarySearchTree? Right
    {
        get
        {
            if (_root?.Right == null)
            {
                return null;
            }
            return new BinarySearchTree(_root.Right.Value) { _root = _root.Right };
        }
    }

    public BinarySearchTree Add(int value)
    {
        if (_root == null)
        {
            _root = new Node(value);
        }
        else
        {
            AddNode(_root, value);
        }
        return this;
    }

    private void AddNode(Node node, int value)
    {
        if (value <= node.Value)
        {
            if (node.Left == null)
            {
                node.Left = new Node(value);
            }
            else
            {
                AddNode(node.Left, value);
            }
        }
        else
        {
            if (node.Right == null)
            {
                node.Right = new Node(value);
            }
            else
            {
                AddNode(node.Right, value);
            }
        }
    }

    public IEnumerator<int> GetEnumerator()
    {
        return InOrderTraversal(_root).GetEnumerator();
    }

    private IEnumerable<int> InOrderTraversal(Node? node)
    {
        if (node != null)
        {
            foreach (var value in InOrderTraversal(node.Left))
            {
                yield return value;
            }
            yield return node.Value;
            foreach (var value in InOrderTraversal(node.Right))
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