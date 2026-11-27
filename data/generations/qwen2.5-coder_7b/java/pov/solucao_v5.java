import java.util.*;

class Tree {
    private final String label;
    private final List<Tree> children;

    public Tree(String label) {
        this(label, new ArrayList<>());
    }

    public Tree(String label, List<Tree> children) {
        this.label = label;
        this.children = children;
    }

    public static Tree of(String label) {
        return new Tree(label);
    }

    public static Tree of(String label, List<Tree> children) {
        return new Tree(label, children);
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || getClass() != o.getClass()) return false;
        Tree tree = (Tree) o;
        return label.equals(tree.label)
                && children.size() == tree.children.size()
                && children.containsAll(tree.children)
                && tree.children.containsAll(children);
    }

    @Override
    public int hashCode() {
        return Objects.hash(label, children);
    }

    @Override
    public String toString() {
        return "Tree{" + label +
                ", " + children +
                "}";
    }

    public Tree fromPov(String fromNode) {
        if (!containsNode(this, fromNode)) {
            throw new UnsupportedOperationException("No path found");
        }
        return reorientTree(this, fromNode);
    }

    public List<String> pathTo(String fromNode, String toNode) {
        if (!containsNode(this, fromNode) || !containsNode(this, toNode)) {
            throw new UnsupportedOperationException("No path found");
        }
        return findPath(this, fromNode, toNode, new ArrayList<>());
    }

    private boolean containsNode(Tree node, String label) {
        if (node.label.equals(label)) {
            return true;
        }
        for (Tree child : node.children) {
            if (containsNode(child, label)) {
                return true;
            }
        }
        return false;
    }

    private Tree reorientTree(Tree node, String fromNode) {
        if (node.label.equals(fromNode)) {
            return node;
        }
        for (Tree child : node.children) {
            if (containsNode(child, fromNode)) {
                List<Tree> newChildren = new ArrayList<>();
                newChildren.add(child);
                newChildren.addAll(node.children.stream().filter(c -> !c.equals(child)).toList());
                return new Tree(fromNode, newChildren);
            }
        }
        throw new UnsupportedOperationException("Tree could not be reoriented");
    }

    private List<String> findPath(Tree node, String fromNode, String toNode, List<String> path) {
        path.add(node.label);
        if (node.label.equals(toNode)) {
            return new ArrayList<>(path);
        }
        for (Tree child : node.children) {
            List<String> result = findPath(child, fromNode, toNode, new ArrayList<>(path));
            if (result != null) {
                return result;
            }
        }
        return null;
    }
}