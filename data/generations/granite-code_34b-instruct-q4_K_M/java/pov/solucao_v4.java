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
        if (this.label.equals(fromNode)) {
            return this;
        }

        for (Tree child : this.children) {
            Tree result = child.fromPov(fromNode);
            if (result != null) {
                List<Tree> newChildren = new ArrayList<>(this.children);
                newChildren.remove(child);
                newChildren.add(result);
                return Tree.of(this.label, newChildren);
            }
        }

        return null;
    }

    public List<String> pathTo(String fromNode, String toNode) {
        if (this.label.equals(fromNode) && this.label.equals(toNode)) {
            return Collections.singletonList(this.label);
        }

        for (Tree child : this.children) {
            List<String> result = child.pathTo(fromNode, toNode);
            if (result != null) {
                result.add(0, this.label);
                return result;
            }
        }

        return null;
    }
}