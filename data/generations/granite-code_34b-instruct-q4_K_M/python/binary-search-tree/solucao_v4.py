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
            self.root = self._insert(data, self.root)

    def data(self):
        return self.root.data

    def sorted_data(self):
        return self._sorted_data(self.root)

    def _insert(self, data, node):
        if node is None:
            return TreeNode(data)
        if data <= node.data:
            node.left = self._insert(data, node.left)
        else:
            node.right = self._insert(data, node.right)
        return node

    def _sorted_data(self, node):
        if node is None:
            return []
        return self._sorted_data(node.left) + [node.data] + self._sorted_data(node.right)