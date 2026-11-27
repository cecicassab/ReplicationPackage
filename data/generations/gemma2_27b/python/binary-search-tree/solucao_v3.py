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
        return self._data_helper(self.root)

    def _data_helper(self, node):
        if node is None:
            return []
        return self._data_helper(node.left) + [node.data] + self._data_helper(node.right)

    def sorted_data(self):
        return sorted(self.data())

    def insert(self, data):
        self.root = self._insert_helper(self.root, data)

    def _insert_helper(self, node, data):
        if node is None:
            return TreeNode(data)
        if data < node.data:
            node.left = self._insert_helper(node.left, data)
        else:
            node.right = self._insert_helper(node.right, data)
        return node