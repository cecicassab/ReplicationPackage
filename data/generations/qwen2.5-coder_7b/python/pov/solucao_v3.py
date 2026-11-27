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
        return self.reparent(new_root)

    def path_to(self, from_node, to_node):
        if from_node not in self.get_all_nodes() or to_node not in self.get_all_nodes():
            raise ValueError(f"One or both nodes {from_node} and {to_node} not found in the tree")
        return self.find_path(from_node, to_node)

    def get_all_nodes(self):
        nodes = set()
        def traverse(node):
            nodes.add(node.label)
            for child in node.children:
                traverse(child)
        traverse(self)
        return nodes

    def find_node(self, label):
        def traverse(node):
            if node.label == label:
                return node
            for child in node.children:
                result = traverse(child)
                if result:
                    return result
            return None
        return traverse(self)

    def reparent(self, new_root):
        new_tree = Tree(new_root.label)
        def traverse(node):
            if node != new_root:
                new_tree.children.append(Tree(node.label))
                for child in node.children:
                    traverse(child)
        traverse(self)
        return new_tree

    def find_path(self, from_node, to_node):
        def traverse(node, path):
            if node.label == from_node:
                return path + [node.label]
            for child in node.children:
                result = traverse(child, path + [node.label])
                if result:
                    return result
            return None
        path = traverse(self, [])
        if path is None:
            raise ValueError(f"No path found from {from_node} to {to_node}")
        return path + [to_node]