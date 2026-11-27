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
        if from_node not in self._get_labels():
            raise ValueError(f"Node {from_node} not found in the tree")
        new_root = self._find_node(from_node)
        return self._reparent(new_root)

    def path_to(self, from_node, to_node):
        if from_node not in self._get_labels() or to_node not in self._get_labels():
            raise ValueError(f"One or both nodes {from_node} and {to_node} not found in the tree")
        return self._find_path(from_node, to_node)

    def _get_labels(self):
        labels = set()
        for child in self.children:
            labels.add(child.label)
            labels.update(child._get_labels())
        return labels

    def _find_node(self, label):
        if self.label == label:
            return self
        for child in self.children:
            result = child._find_node(label)
            if result:
                return result
        return None

    def _reparent(self, new_root):
        new_tree = Tree(new_root.label)
        new_tree.children = new_root.children
        new_root.children = []
        return new_tree

    def _find_path(self, from_node, to_node):
        if self.label == from_node:
            return [from_node, to_node] if self.label == to_node else []
        for child in self.children:
            path = child._find_path(from_node, to_node)
            if path:
                return [self.label] + path
        return []