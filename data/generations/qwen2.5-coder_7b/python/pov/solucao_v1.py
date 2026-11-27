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
        if from_node not in self.get_labels():
            raise ValueError(f"Node {from_node} not found in the tree")
        new_root = self.find_node(from_node)
        return self.reparent(new_root)

    def path_to(self, from_node, to_node):
        if from_node not in self.get_labels() or to_node not in self.get_labels():
            raise ValueError(f"Node {from_node} or {to_node} not found in the tree")
        return self.find_path(from_node, to_node)

    def get_labels(self):
        labels = [self.label]
        for child in self.children:
            labels.extend(child.get_labels())
        return labels

    def find_node(self, label):
        if self.label == label:
            return self
        for child in self.children:
            result = child.find_node(label)
            if result:
                return result
        return None

    def reparent(self, new_root):
        new_tree = Tree(new_root.label)
        new_tree.children = new_root.children
        return new_tree

    def find_path(self, from_node, to_node):
        path = []
        for child in self.children:
            path.extend(child.find_path(from_node, to_node))
            if path:
                path.insert(0, self.label)
                return path
        return []