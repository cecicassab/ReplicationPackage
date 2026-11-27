class Zipper:
    def __init__(self, tree, path=None):
        self.tree = tree
        self.path = path if path is not None else []

    @staticmethod
    def from_tree(tree):
        return Zipper(tree)

    def to_tree(self):
        if not self.path:
            return self.tree
        else:
            parent, left, right, direction = self.path[-1]
            if direction == 'left':
                return parent[:left] + [self.tree] + parent[left+1:]
            else:
                return parent[:right] + [self.tree] + parent[right+1:]

    def value(self):
        return self.tree['value']

    def set_value(self, value):
        new_tree = self.tree.copy()
        new_tree['value'] = value
        return Zipper(new_tree, self.path)

    def left(self):
        if 'left' in self.tree and self.tree['left'] is not None:
            new_path = self.path + [(self.tree, 0, 1, 'left')]
            return Zipper(self.tree['left'], new_path)
        return None

    def set_left(self, subtree):
        new_tree = self.tree.copy()
        new_tree['left'] = subtree
        return Zipper(new_tree, self.path)

    def right(self):
        if 'right' in self.tree and self.tree['right'] is not None:
            new_path = self.path + [(self.tree, 1, 0, 'right')]
            return Zipper(self.tree['right'], new_path)
        return None

    def set_right(self, subtree):
        new_tree = self.tree.copy()
        new_tree['right'] = subtree
        return Zipper(new_tree, self.path)

    def up(self):
        if self.path:
            parent, left, right, direction = self.path[-1]
            return Zipper(parent, self.path[:-1])
        return None