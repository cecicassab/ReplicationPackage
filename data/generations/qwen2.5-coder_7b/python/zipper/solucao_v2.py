class Zipper:
    @staticmethod
    def from_tree(tree):
        return Zipper(tree, None, None, None)

    def __init__(self, tree, parent, prev, next):
        self.tree = tree
        self.parent = parent
        self.prev = prev
        self.next = next

    def value(self):
        return self.tree['value']

    def set_value(self, value):
        return Zipper({'value': value, 'children': self.tree['children']}, self.parent, self.prev, self.next)

    def left(self):
        if self.tree['children']:
            return Zipper(self.tree['children'][0], self, None, self.tree['children'][1:])
        return self

    def set_left(self, tree):
        children = self.tree['children'][:]
        if self.prev:
            index = self.prev['children'].index(self.tree)
            self.prev['children'][index] = tree
        else:
            children[0] = tree
        return Zipper({'value': self.tree['value'], 'children': children}, self.parent, self.prev, self.next)

    def right(self):
        if self.prev and self.prev['children']:
            return Zipper(self.prev['children'][1], self.parent, self.prev, self.prev['children'][2:])
        return self

    def set_right(self, tree):
        children = self.prev['children'][:]
        if self.prev:
            index = self.prev['children'].index(self.tree)
            self.prev['children'][index + 1] = tree
        else:
            children[1] = tree
        return Zipper({'value': self.tree['value'], 'children': children}, self.parent, self.prev, self.next)

    def up(self):
        if self.parent:
            return Zipper(self.parent['value'], self.parent['parent'], self.parent['prev'], self.parent['next'])
        return self

    def to_tree(self):
        if self.parent:
            children = self.parent['children'][:]
            index = self.parent['children'].index(self.tree)
            children[index] = self.to_tree()
            return self.parent
        return self.tree