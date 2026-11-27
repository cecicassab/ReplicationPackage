class TreeNode:
    def __init__(self, data, left=None, right=None):
        self.data = data
        self.left = left
        self.right = right

    def __str__(self):
        return f'TreeNode(data={self.data}, left={self.left}, right={self.right})'


class BinarySearchTree:
    def __init__(self, tree_data):
        self.root = self._build_tree(tree_data)

    def _build_tree(self, tree_data):
        if not tree_data:
            return None

        mid = len(tree_data) // 2
        node = TreeNode(tree_data[mid])
        node.left = self._build_tree(tree_data[:mid])
        node.right = self._build_tree(tree_data[mid + 1:])
        return node

    def data(self):
        return self._data_in_order(self.root)

    def _data_in_order(self, node):
        if not node:
            return []

        return (self._data_in_order(node.left) +
                [node.data] +
                self._data_in_order(node.right))

    def sorted_data(self):
        return self._sorted_data_in_order(self.root)

    def _sorted_data_in_order(self, node):
        if not node:
            return []

        return (self._sorted_data_in_order(node.left) +
                [node.data] +
                self._sorted_data_in_order(node.right))