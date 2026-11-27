def from_pov(self, from_node):
    if from_node not in [node.label for node in self.children]:
        raise ValueError(f"from_node {from_node} not in tree")
    new_root = self.children[self.children.index(
        [node for node in self.children if node.label == from_node][0])]
    new_root.children = [node for node in self.children if node.label != from_node]
    return new_root


def path_to(self, from_node, to_node):
    if from_node == to_node:
        return [from_node]
    for node in self.children:
        if node.label == to_node:
            return [from_node, to_node]
        if node.label == from_node:
            return [from_node] + node.path_to(from_node=from_node, to_node=to_node)
    for node in self.children:
        if node.label != from_node:
            path = node.path_to(from_node=from_node, to_node=to_node)
            if path:
                return [node.label] + path
    return []