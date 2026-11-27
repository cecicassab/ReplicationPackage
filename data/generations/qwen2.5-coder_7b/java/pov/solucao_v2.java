public Tree fromPov(String fromNode) {
    if (!containsNode(this, fromNode)) {
        throw new UnsupportedOperationException("Node not found in the tree");
    }
    return reorientTree(this, fromNode);
}

public List<String> pathTo(String fromNode, String toNode) {
    if (!containsNode(this, fromNode) || !containsNode(this, toNode)) {
        throw new UnsupportedOperationException("One or both nodes not found in the tree");
    }
    return findPath(this, fromNode, toNode);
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
            newChildren.removeIf(c -> c.label.equals(fromNode));
            newChildren.add(reorientTree(child, fromNode));
            return new Tree(fromNode, newChildren);
        }
    }
    throw new UnsupportedOperationException("Node not found in the tree");
}

private List<String> findPath(Tree tree, String fromNode, String toNode) {
    if (tree.label.equals(fromNode)) {
        return Collections.singletonList(fromNode);
    }
    for (Tree child : tree.children) {
        List<String> path = findPath(child, fromNode, toNode);
        if (path != null) {
            path.add(0, tree.label);
            return path;
        }
    }
    return null;
}