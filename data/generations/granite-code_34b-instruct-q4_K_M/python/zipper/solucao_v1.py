class Zipper:
    @staticmethod
    def from_tree(tree):
        return Zipper(tree, None)

    def __init__(self, tree, parent):
        self.tree = tree
        self.parent = parent

    def value(self):
        return self.tree.value

    def set_value(self, value):
        return Zipper(self.tree.set_value(value), self.parent)

    def left(self):
        if self.tree.left is None:
            return None
        return Zipper(self.tree.left, self)

    def set_left(self, left):
        if self.tree.left is None:
            return self
        return Zipper(self.tree.set_left(left), self.parent)

    def right(self):
        if self.tree.right is None:
            return None
        return Zipper(self.tree.right, self)

    def set_right(self, right):
        if self.tree.right is None:
            return self
        return Zipper(self.tree.set_right(right), self.parent)

    def up(self):
        return self.parent

    def to_tree(self):
        return self.tree