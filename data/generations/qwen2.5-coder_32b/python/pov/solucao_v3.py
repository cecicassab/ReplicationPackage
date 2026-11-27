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
            if node.label == from_node:
                return Tree(node.label, [reparent(child, node) for child in node.children if child.label != parent.label] + [parent])
            new_children = [reparent(child, node) for child in node.children]
            return Tree(node.label, [child for child in new_children if child is not None])

        root = self
        target_node = find_node(root, from_node)
        if not target_node:
            raise ValueError(f"Node {from_node} is not in the tree")
        if target_node == root:
            return root
        new_root = reparent(root, Tree(None))
        return new_root.children[0]

    def path_to(self, from_node, to_node):
        def find_path(node, target, path):
            if node.label == target:
                return path + [node.label]
            for child in node.children:
                result = find_path(child, target, path + [node.label])
                if result:
                    return result
            return None

        start_path = find_path(self, from_node, [])
        if not start_path:
            raise ValueError(f"Node {from_node} is not in the tree")
        end_path = find_path(self, to_node, [])
        if not end_path:
            raise ValueError(f"Node {to_node} is not in the tree")

        common_ancestor = None
        for a, b in zip(start_path, end_path):
            if a == b:
                common_ancestor = a
            else:
                break

        if common_ancestor is None:
            return start_path + end_path[::-1][1:]
        else:
            start_index = start_path.index(common_ancestor)
            end_index = end_path.index(common_ancestor)
            return start_path[:start_index][::-1] + end_path[end_index:]