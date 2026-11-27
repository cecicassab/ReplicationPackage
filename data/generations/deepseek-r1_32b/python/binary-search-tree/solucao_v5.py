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
        for data in tree_data:
            self.insert(data)

    def data(self):
        return self.root

    def sorted_data(self):
        result = []
        self._in_order_traversal(self.root, result)
        return result

    def insert(self, data):
        if self.root is None:
            self.root = TreeNode(data)
        else:
            current = self.root
            while True:
                if data <= current.data:
                    if current.left is None:
                        current.left = TreeNode(data)
                        break
                    else:
                        current = current.left
                else:
                    if current.right is None:
                        current.right = TreeNode(data)
                        break
                    else:
                        current = current.right

    def _in_order_traversal(self, node, result):
        if node is not None:
            self._in_order_traversal(node.left, result)
            result.append(node.data)
            self._in_order_traversal(node.right, result)