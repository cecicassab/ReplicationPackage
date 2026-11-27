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
        if (label.equals(fromNode)) {
            return this;
        }
        List<Tree> newChildren = new ArrayList<>();
        for (Tree child : children) {
            Tree newChild = child.fromPov(fromNode);
            if (newChild != null) {
                newChildren.add(newChild);
            }
        }
        if (newChildren.size() > 0) {
            return new Tree(label, newChildren);
        }
        return null;
    }

    public List<String> pathTo(String fromNode, String toNode) {
        if (label.equals(fromNode) && label.equals(toNode)) {
            return List.of(label);
        }
        for (Tree child : children) {
            List<String> path = child.pathTo(fromNode, toNode);
            if (path != null) {
                path.add(0, label);
                return path;
            }
        }
        return null;
    }
}