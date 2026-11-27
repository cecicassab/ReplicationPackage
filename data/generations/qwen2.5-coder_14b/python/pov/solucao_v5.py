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
        if not self._find_node(from_node):
            raise ValueError(f"Node {from_node} not found in the tree.")
        return self._reorient_tree(from_node)

    def path_to(self, from_node, to_node):
        if not self._find_node(from_node) or not self._find_node(to_node):
            raise ValueError(f"Node {from_node} or {to_node} not found in the tree.")
        path = self._find_path(from_node, to_node)
        if not path:
            raise ValueError(f"No path found between nodes {from_node} and {to_node}.")
        return path

    def _find_node(self, label, node=None):
        if node is None:
            node = self
        if node.label == label:
            return node
        for child in node.children:
            result = self._find_node(label, child)
            if result:
                return result
        return None

    def _reorient_tree(self, from_node):
        def reorient(node, parent=None):
            if node.label == from_node:
                return Tree(node.label, [reorient(child, node) for child in node.children])
            new_children = [reorient(child, node) for child in node.children if child.label != from_node]
            if parent:
                new_children.append(reorient(parent, None))
            return Tree(node.label, new_children)

        return reorient(self)

    def _find_path(self, from_node, to_node):
        def find_path(node, target, path):
            if node.label == target:
                return path + [node.label]
            for child in node.children:
                result = find_path(child, target, path + [node.label])
                if result:
                    return result
            return None

        start_node = self._find_node(from_node)
        return find_path(start_node, to_node, [])