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
        def find_node(node, target):
            if node.label == target:
                return node
            for child in node.children:
                result = find_node(child, target)
                if result:
                    return result
            return None

        def reparent(node, parent):
            new_children = [reparent(child, node) for child in node.children if child != parent]
            return Tree(node.label, new_children)

        root = find_node(self, from_node)
        if not root:
            raise ValueError(f"Node {from_node} is not in the tree")
        return reparent(root, None)

    def path_to(self, from_node, to_node):
        def find_path(node, target, path):
            if node.label == target:
                return path + [node.label]
            for child in node.children:
                result = find_path(child, target, path + [node.label])
                if result:
                    return result
            return None

        start_node = find_node(self, from_node)
        if not start_node:
            raise ValueError(f"Node {from_node} is not in the tree")
        
        path = find_path(start_node, to_node, [])
        if not path:
            raise ValueError(f"No path found from {from_node} to {to_node}")
        
        return path