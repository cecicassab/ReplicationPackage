class Zipper:
    @staticmethod
    def from_tree(tree):
        return Zipper(tree, None)

    def __init__(self, tree, parent):
        self.tree = tree
        self.parent = parent

    def value(self):
        return self.tree.value

    def set_value(self, new_value):
        return Zipper(self.tree.set_value(new_value), self.parent)

    def left(self):
        if len(self.tree.children) == 0:
            return None
        return Zipper(self.tree.children[0], self)

    def set_left(self, new_left):
        if len(self.tree.children) == 0:
            return self
        return Zipper(self.tree.set_children([new_left] + self.tree.children[1:]), self.parent)

    def right(self):
        if len(self.tree.children) < 2:
            return None
        return Zipper(self.tree.children[1], self)

    def set_right(self, new_right):
        if len(self.tree.children) < 2:
            return self
        return Zipper(self.tree.set_children(self.tree.children[:1] + [new_right]), self.parent)

    def up(self):
        return self.parent

    def to_tree(self):
        return self.tree