class Zipper:
    @staticmethod
    def from_tree(tree):
        return Zipper(tree, None, None, None)

    def __init__(self, value, left, right, parent):
        self.value = value
        self.left = left
        self.right = right
        self.parent = parent

    def value(self):
        return self.value

    def set_value(self, new_value):
        return Zipper(new_value, self.left, self.right, self.parent)

    def left(self):
        return self.left

    def set_left(self, new_left):
        return Zipper(self.value, new_left, self.right, self.parent)

    def right(self):
        return self.right

    def set_right(self, new_right):
        return Zipper(self.value, self.left, new_right, self.parent)

    def up(self):
        return self.parent

    def to_tree(self):
        if self.left is None and self.right is None:
            return self.value
        return (self.value, self.left.to_tree(), self.right.to_tree())