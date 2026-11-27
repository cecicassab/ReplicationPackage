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
        if from_node not in self.get_all_nodes():
            raise ValueError(f"Node {from_node} not found in the tree")
        return self.reparent_tree(from_node)

    def path_to(self, from_node, to_node):
        if from_node not in self.get_all_nodes() or to_node not in self.get_all_nodes():
            raise ValueError(f"One or both nodes {from_node} and {to_node} not found in the tree")
        return self.find_path(from_node, to_node)

    def get_all_nodes(self):
        nodes = [self.label]
        for child in self.children:
            nodes.extend(child.get_all_nodes())
        return nodes

    def reparent_tree(self, new_root):
        if new_root == self.label:
            return self
        for child in self.children:
            if new_root in child.get_all_nodes():
                new_root_node = child.find_node(new_root)
                new_root_node.children = self.children
                self.children = [child for child in self.children if child.label != new_root]
                new_root_node.children.append(self)
                return new_root_node
        raise ValueError(f"Node {new_root} not found in the tree")

    def find_node(self, label):
        if self.label == label:
            return self
        for child in self.children:
            result = child.find_node(label)
            if result:
                return result
        return None

    def find_path(self, from_node, to_node, path=None):
        if path is None:
            path = []
        path = path + [self.label]
        if self.label == from_node:
            return self.find_path_to_node(to_node, path)
        for child in self.children:
            new_path = child.find_path(from_node, to_node, path)
            if new_path:
                return new_path
        return None

    def find_path_to_node(self, to_node, path):
        if self.label == to_node:
            return path
        for child in self.children:
            result = child.find_path_to_node(to_node, path)
            if result:
                return result
        return None