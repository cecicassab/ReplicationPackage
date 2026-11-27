class Zipper:
    @staticmethod
    def from_tree(tree):
        return Zipper(tree, None, None, None)

    def __init__(self, tree, parent, left, right):
        self.tree = tree
        self.parent = parent
        self.left = left
        self.right = right

    def value(self):
        return self.tree['value']

    def set_value(self, value):
        return Zipper({'value': value, 'children': self.tree['children']}, self.parent, self.left, self.right)

    def left(self):
        if self.left is not None:
            return Zipper(self.left, self, None, None)
        return None

    def set_left(self, left):
        return Zipper(self.tree, self.parent, left, self.right)

    def right(self):
        if self.right is not None:
            return Zipper(self.right, self, None, None)
        return None

    def set_right(self, right):
        return Zipper(self.tree, self.parent, self.left, right)

    def up(self):
        if self.parent is not None:
            parent_tree = self.parent.tree
            parent_children = parent_tree['children']
            index = parent_children.index(self.tree)
            if index > 0:
                left = parent_children[index - 1]
            else:
                left = None
            if index < len(parent_children) - 1:
                right = parent_children[index + 1]
            else:
                right = None
            return Zipper(self.parent.tree, self.parent.parent, left, right)
        return None

    def to_tree(self):
        if self.parent is None:
            return self.tree
        else:
            parent_tree = self.parent.tree
            parent_children = parent_tree['children']
            index = parent_children.index(self.tree)
            parent_children[index] = self.to_tree()
            return parent_tree