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
        if self.left:
            return Zipper(self.left['tree'], self, self.left['left'], self.left['right'])
        return None

    def set_left(self, left):
        if self.parent:
            return Zipper(self.parent['tree'], self.parent['parent'], {'tree': left, 'left': self.parent['left'], 'right': self.parent['right']}, self.parent['right'])
        return None

    def right(self):
        if self.right:
            return Zipper(self.right['tree'], self, self.right['left'], self.right['right'])
        return None

    def set_right(self, right):
        if self.parent:
            return Zipper(self.parent['tree'], self.parent['parent'], self.parent['left'], {'tree': right, 'left': self.parent['left'], 'right': self.parent['right']})
        return None

    def up(self):
        if self.parent:
            return Zipper(self.parent['tree'], self.parent['parent'], self.parent['left'], self.parent['right'])
        return None

    def to_tree(self):
        if self.parent:
            if self == self.parent['left']:
                return {'tree': self.tree, 'left': self.to_tree(), 'right': self.parent['right']}
            else:
                return {'tree': self.tree, 'left': self.parent['left'], 'right': self.to_tree()}
        return self.tree