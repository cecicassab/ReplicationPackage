class Zipper:
    @staticmethod
    def from_tree(tree):
        return Zipper(tree, None)

    def __init__(self, tree, parent):
        self.tree = tree
        self.parent = parent

    def value(self):
        return self.tree['value']

    def set_value(self, value):
        new_tree = self.tree.copy()
        new_tree['value'] = value
        return Zipper(new_tree, self.parent)

    def left(self):
        if 'left' not in self.tree or not self.tree['left']:
            return None
        return Zipper(self.tree['left'], self)

    def set_left(self, left):
        new_tree = self.tree.copy()
        new_tree['left'] = left
        return Zipper(new_tree, self.parent)

    def right(self):
        if 'right' not in self.tree or not self.tree['right']:
            return None
        return Zipper(self.tree['right'], self)

    def set_right(self, right):
        new_tree = self.tree.copy()
        new_tree['right'] = right
        return Zipper(new_tree, self.parent)

    def up(self):
        return self.parent

    def to_tree(self):
        if self.parent is None:
            return self.tree
        else:
            return self.parent.to_tree()