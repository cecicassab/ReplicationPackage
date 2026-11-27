public Tree fromPov(String fromNode) {
    if (!label.equals(fromNode)) {
        throw new UnsupportedOperationException("Tree could not be reoriented");
    }
    return this;
}

public List<String> pathTo(String fromNode, String toNode) {
    if (!label.equals(fromNode)) {
        throw new UnsupportedOperationException("No path found");
    }
    List<String> path = new ArrayList<>();
    findPath(this, toNode, path);
    return path;
}

private boolean findPath(Tree node, String toNode, List<String> path) {
    if (node.label.equals(toNode)) {
        path.add(node.label);
        return true;
    }
    for (Tree child : node.children) {
        if (findPath(child, toNode, path)) {
            path.add(0, node.label);
            return true;
        }
    }
    return false;
}