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
        if from_node == self.label:
            return self
        for child in self.children:
            result = child.from_pov(from_node)
            if result:
                return result

    def path_to(self, from_node, to_node):
        if from_node == self.label:
            if to_node in [node.label for node in self.children]:
                return [self.label, to_node]
            for child in self.children:
                result = child.path_to(from_node, to_node)
                if result:
                    return [self.label] + result
        else:
            for child in self.children:
                result = child.path_to(from_node, to_node)
                if result:
                    return result