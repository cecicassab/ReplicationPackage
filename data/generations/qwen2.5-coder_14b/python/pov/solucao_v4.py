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

        def reorient_tree(node, parent=None):
            new_node = Tree(node.label)
            if parent:
                new_node.children.append(Tree(parent.label))
            for child in node.children:
                if child.label != parent.label:
                    new_node.children.append(reorient_tree(child, node))
            return new_node

        start_node = find_node(self, from_node)
        if not start_node:
            raise ValueError(f"Node {from_node} not found in the tree.")
        return reorient_tree(start_node)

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
            raise ValueError(f"Node {from_node} not found in the tree.")
        end_path = find_path(self, to_node, [])
        if not end_path:
            raise ValueError(f"Node {to_node} not found in the tree.")

        common_ancestor = None
        for i in range(min(len(start_path), len(end_path))):
            if start_path[i] == end_path[i]:
                common_ancestor = start_path[i]
            else:
                break

        if not common_ancestor:
            raise ValueError("No path found between nodes.")

        start_index = start_path.index(common_ancestor)
        end_index = end_path.index(common_ancestor)

        return start_path[:start_index][::-1] + end_path[end_index:]