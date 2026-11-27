class Zipper:
    def __init__(self, tree, path=None):
        self.tree = tree
        self.path = path if path is not None else []

    @staticmethod
    def from_tree(tree):
        return Zipper(tree)

    def value(self):
        return self.tree.value

    def set_value(self, new_value):
        self.tree.value = new_value
        return self

    def left(self):
        if self.tree.left:
            return Zipper(self.tree.left, self.path + ['left'])
        return None

    def set_left(self, new_tree):
        self.tree.left = new_tree
        return self

    def right(self):
        if self.tree.right:
            return Zipper(self.tree.right, self.path + ['right'])
        return None

    def set_right(self, new_tree):
        self.tree.right = new_tree
        return self

    def up(self):
        if self.path:
            parent_path = self.path[:-1]
            last_direction = self.path[-1]
            parent_zipper = Zipper(self.tree.parent, parent_path)
            if last_direction == 'left':
                parent_zipper.set_left(self.tree)
            else:
                parent_zipper.set_right(self.tree)
            return parent_zipper
        return None

    def to_tree(self):
        return self.tree