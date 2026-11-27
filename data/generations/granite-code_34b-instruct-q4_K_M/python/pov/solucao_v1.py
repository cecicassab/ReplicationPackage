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
        if from_node not in [self.label] + [c.label for c in self.children]:
            raise ValueError(f"Invalid from_node: {from_node}")

        if from_node == self.label:
            return self

        for child in self.children:
            if from_node == child.label:
                return child
            try:
                return child.from_pov(from_node)
            except ValueError:
                pass

        raise ValueError(f"from_node not found in tree: {from_node}")

    def path_to(self, from_node, to_node):
        if from_node == to_node:
            return [from_node]

        try:
            child = self.from_pov(from_node).children
        except ValueError:
            raise ValueError(f"from_node not found in tree: {from_node}")

        for node in child:
            if node.label == to_node:
                return [from_node, to_node]
            try:
                return [from_node] + node.path_to(from_node=to_node, to_node=to_node)
            except ValueError:
                pass

        raise ValueError(f"path not found between {from_node} and {to_node}")