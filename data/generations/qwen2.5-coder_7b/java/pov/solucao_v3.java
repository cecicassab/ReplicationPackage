public Tree fromPov(String fromNode) {
    if (!containsNode(this, fromNode)) {
        throw new UnsupportedOperationException("Node " + fromNode + " not found in the tree");
    }
    return reorientTree(this, fromNode);
}

private boolean containsNode(Tree tree, String label) {
    if (tree.label.equals(label)) {
        return true;
    }
    for (Tree child : tree.children) {
        if (containsNode(child, label)) {
            return true;
        }
    }
    return false;
}

private Tree reorientTree(Tree tree, String fromNode) {
    if (tree.label.equals(fromNode)) {
        return tree;
    }
    for (Tree child : tree.children) {
        if (containsNode(child, fromNode)) {
            List<Tree> newChildren = new ArrayList<>();
            newChildren.addAll(child.children);
            newChildren.removeIf(subChild -> subChild.label.equals(fromNode));
            newChildren.add(reorientTree(child, fromNode));
            return new Tree(fromNode, newChildren);
        }
    }
    throw new UnsupportedOperationException("Node " + fromNode + " not found in the tree");
}

public List<String> pathTo(String fromNode, String toNode) {
    if (!containsNode(this, fromNode) || !containsNode(this, toNode)) {
        throw new UnsupportedOperationException("One or both nodes not found in the tree");
    }
    List<String> path = new ArrayList<>();
    findPath(this, fromNode, toNode, path);
    if (path.isEmpty()) {
        throw new UnsupportedOperationException("No path found");
    }
    return path;
}

private boolean findPath(Tree tree, String fromNode, String toNode, List<String> path) {
    if (tree.label.equals(fromNode)) {
        path.add(fromNode);
        return true;
    }
    for (Tree child : tree.children) {
        if (findPath(child, fromNode, toNode, path)) {
            path.add(child.label);
            return true;
        }
    }
    return false;
}