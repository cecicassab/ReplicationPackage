using System.Collections;
using System.Collections.Generic;

public class BinarySearchTree : IEnumerable<int>
{
    private class Node
    {
        public int Value { get; set; }
        public Node Left { get; set; }
        public Node Right { get; set; }

        public Node(int value)
        {
            Value = value;
            Left = null;
            Right = null;
        }
    }

    private Node root;

    public BinarySearchTree(int value)
    {
        root = new Node(value);
    }

    public BinarySearchTree(IEnumerable<int> values)
    {
        root = null;
        foreach (var value in values)
        {
            Add(value);
        }
    }

    public int Value
    {
        get
        {
            if (root == null)
            {
                throw new InvalidOperationException("The tree is empty.");
            }
            return root.Value;
        }
    }

    public BinarySearchTree? Left
    {
        get
        {
            if (root == null)
            {
                return null;
            }
            return root.Left == null ? null : new BinarySearchTree(root.Left.Value);
        }
    }

    public BinarySearchTree? Right
    {
        get
        {
            if (root == null)
            {
                return null;
            }
            return root.Right == null ? null : new BinarySearchTree(root.Right.Value);
        }
    }

    public BinarySearchTree Add(int value)
    {
        if (root == null)
        {
            root = new Node(value);
        }
        else
        {
            AddRecursive(root, value);
        }
        return this;
    }

    private void AddRecursive(Node node, int value)
    {
        if (value <= node.Value)
        {
            if (node.Left == null)
            {
                node.Left = new Node(value);
            }
            else
            {
                AddRecursive(node.Left, value);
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
                AddRecursive(node.Right, value);
            }
        }
    }

    public IEnumerator<int> GetEnumerator()
    {
        return InOrderTraversal(root).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    private IEnumerable<int> InOrderTraversal(Node node)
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
}