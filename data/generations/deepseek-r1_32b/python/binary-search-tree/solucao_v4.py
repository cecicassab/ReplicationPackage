class TreeNode:
    def __init__(self, data, left=None, right=None):
        self.data = data
        self.left = left
        self.right = right

    def __str__(self):
        return f'TreeNode(data={self.data}, left={self.left}, right={self.right})'

class BinarySearchTree:
    def __init__(self, tree_data):
        self.root = None
        for value in tree_data:
            if self.root is None:
                self.root = TreeNode(value)
            else:
                current = self.root
                while True:
                    if value <= current.data:
                        if current.left is None:
                            current.left = TreeNode(value)
                            break
                        else:
                            current = current.left
                    else:
                        if current.right is None:
                            current.right = TreeNode(value)
                            break
                        else:
                            current = current.right

    def data(self):
        return self.root

    def sorted_data(self):
        result = []
        stack = []
        current = self.root
        while current is not None or stack:
            while current is not None:
                stack.append(current)
                current = current.left
            current = stack.pop()
            result.append(current.data)
            current = current.right
        return result