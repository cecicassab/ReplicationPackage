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
        return self.tree.value

    def set_value(self, value):
        return Zipper(Node(value, self.tree.children), self.parent, self.left, self.right)

    def left(self):
        if self.left:
            return Zipper(self.left.tree, self, self.left.left, self.left.right)
        return None

    def set_left(self, left):
        return Zipper(Node(self.tree.value, [left.tree] + self.tree.children), self.parent, left, self.right)

    def right(self):
        if self.right:
            return Zipper(self.right.tree, self, self.right.left, self.right.right)
        return None

    def set_right(self, right):
        return Zipper(Node(self.tree.value, self.tree.children + [right.tree]), self.parent, self.left, right)

    def up(self):
        if self.parent:
            if self.parent.left == self:
                return Zipper(self.parent.tree, self.parent.parent, self.parent.left, self.parent.right)
            else:
                return Zipper(self.parent.tree, self.parent.parent, self.parent.left, self.parent.right)
        return None

    def to_tree(self):
        if self.parent:
            if self.parent.left == self:
                return Zipper(self.parent.tree, self.parent.parent, self.parent.left, self.parent.right).to_tree()
            else:
                return Zipper(self.parent.tree, self.parent.parent, self.parent.left, self.parent.right).to_tree()
        return self.tree

class Node:
    def __init__(self, value, children=None):
        self.value = value
        self.children = children if children else []