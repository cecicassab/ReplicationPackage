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
            self.root = self._insert(self.root, data)

    def data(self):
        return self._data(self.root, [])

    def sorted_data(self):
        return self._sorted_data(self.root, [])

    def _insert(self, root, data):
        if root is None:
            return TreeNode(data)
        if data <= root.data:
            root.left = self._insert(root.left, data)
        else:
            root.right = self._insert(root.right, data)
        return root

    def _data(self, root, data):
        if root is not None:
            data.append(root.data)
            self._data(root.left, data)
            self._data(root.right, data)
        return data

    def _sorted_data(self, root, data):
        if root is not None:
            self._sorted_data(root.left, data)
            data.append(root.data)
            self._sorted_data(root.right, data)
        return data