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
            return Zipper(self.left, self, None, None)
        return None

    def set_left(self, left):
        return Zipper(self.tree, self.parent, left, self.right)

    def right(self):
        if self.right:
            return Zipper(self.right, self, None, None)
        return None

    def set_right(self, right):
        return Zipper(self.tree, self.parent, self.left, right)

    def up(self):
        if self.parent:
            index = self.parent['children'].index(self.tree)
            if index > 0:
                left = self.parent['children'][index - 1]
            else:
                left = None
            if index < len(self.parent['children']) - 1:
                right = self.parent['children'][index + 1]
            else:
                right = None
            return Zipper(self.parent, self.parent['parent'], left, right)
        return None

    def to_tree(self):
        if self.parent:
            index = self.parent['children'].index(self.tree)
            if index > 0:
                left = self.parent['children'][index - 1]
            else:
                left = None
            if index < len(self.parent['children']) - 1:
                right = self.parent['children'][index + 1]
            else:
                right = None
            parent = self.parent['parent']
            children = self.parent['children']
            children[index] = self.tree
            return Zipper({'value': parent['value'], 'children': children}, parent['parent'], left, right).to_tree()
        return self.tree