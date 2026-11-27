from json import dumps


class Tree:
    def __init__(self, label, children=None):
        self.label = label
        self.children = children if children is not None else []

    def __dict__(self):
        return {self.label: [c.__dict__() for c in sorted(self.children)]}

    def __str__(self, indent=None):
        return dumps(self.__dict__(), indent=indent)

    def __lt__(self, other):
        return self.label < other.label

    def __eq__(self, other):
        return self.__dict__() == other.__dict__()

    def from_pov(self, from_node):
        if self.label == from_node:
            return self
        for child in self.children:
            new_tree = child.from_pov(from_node)
            if new_tree:
                return Tree(self.label, [new_tree])
        raise ValueError(f"Node {from_node} not found in tree.")

    def path_to(self, from_node, to_node):
        if self.label == to_node:
            return [from_node]
        for child in self.children:
            path = child.path_to(from_node, to_node)
            if path:
                return [from_node] + path
        raise ValueError(f"Path from {from_node} to {to_node} not found.")