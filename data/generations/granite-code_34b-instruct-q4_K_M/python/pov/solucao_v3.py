def from_pov(self, from_node):
    if not self.children:
        raise ValueError('Tree cannot be reoriented')
    if from_node not in [node.label for node in self.children]:
        raise ValueError('Invalid from_node')
    new_root = self.children[self.children.index(
        [node for node in self.children if node.label == from_node][0])]
    new_root.children = [
        child for child in self.children if child.label != from_node]
    return new_root


def path_to(self, from_node, to_node):
    if not self.children:
        raise ValueError('Tree cannot be reoriented')
    if from_node == to_node:
        return [from_node]
    if to_node not in [node.label for node in self.children]:
        raise ValueError('Invalid to_node')
    for node in self.children:
        if node.label == to_node:
            return [from_node, to_node]
        if node.children:
            path = node.path_to(from_node=from_node, to_node=to_node)
            if path:
                return [node.label] + path
    return []