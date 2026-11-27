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
        return Zipper(self.tree['left'], (self.tree, 'left'))

    def set_left(self, subtree):
        new_tree = self.tree.copy()
        new_tree['left'] = subtree
        return Zipper(new_tree, self.parent)

    def right(self):
        if 'right' not in self.tree or not self.tree['right']:
            return None
        return Zipper(self.tree['right'], (self.tree, 'right'))

    def set_right(self, subtree):
        new_tree = self.tree.copy()
        new_tree['right'] = subtree
        return Zipper(new_tree, self.parent)

    def up(self):
        if not self.parent:
            return None
        parent_tree, direction = self.parent
        return Zipper(parent_tree, parent_tree.get('parent'))

    def to_tree(self):
        if not self.parent:
            return self.tree
        zipper = self
        while zipper.parent:
            parent_tree, direction = zipper.parent
            if direction == 'left':
                parent_tree['left'] = zipper.tree
            elif direction == 'right':
                parent_tree['right'] = zipper.tree
            zipper = Zipper(parent_tree, parent_tree.get('parent'))
        return zipper.tree