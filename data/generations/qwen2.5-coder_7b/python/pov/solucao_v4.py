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
        new_root = self.find_node(from_node)
        new_tree = self.copy()
        new_tree.label = from_node
        new_tree.children = [c for c in new_tree.children if c.label != from_node]
        new_tree.children.extend(self.reparent_children(new_root, from_node))
        return new_tree

    def path_to(self, from_node, to_node):
        if from_node not in self.get_all_nodes() or to_node not in self.get_all_nodes():
            raise ValueError(f"Node {from_node} or {to_node} not found in the tree")
        path = self.find_path(from_node, to_node)
        if path is None:
            raise ValueError(f"No path found between {from_node} and {to_node}")
        return path

    def get_all_nodes(self):
        nodes = set()
        def traverse(node):
            nodes.add(node.label)
            for child in node.children:
                traverse(child)
        traverse(self)
        return nodes

    def find_node(self, label):
        if self.label == label:
            return self
        for child in self.children:
            result = child.find_node(label)
            if result:
                return result
        return None

    def copy(self):
        new_tree = Tree(self.label)
        for child in self.children:
            new_tree.children.append(child.copy())
        return new_tree

    def reparent_children(self, node, parent_label):
        new_children = []
        for child in node.children:
            if child.label == parent_label:
                new_children.extend(self.reparent_children(child, parent_label))
            else:
                new_children.append(child)
        return new_children

    def find_path(self, from_node, to_node):
        if from_node == to_node:
            return [from_node]
        for child in self.children:
            path = child.find_path(from_node, to_node)
            if path:
                return [self.label] + path
        return None