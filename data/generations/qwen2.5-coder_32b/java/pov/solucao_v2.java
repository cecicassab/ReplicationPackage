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
        return fromPovHelper(this, fromNode, null);
    }

    private Tree fromPovHelper(Tree current, String target, Tree parent) {
        if (current.label.equals(target)) {
            return new Tree(current.label, reparent(current, parent));
        }
        for (Tree child : current.children) {
            Tree result = fromPovHelper(child, target, current);
            if (result != null) {
                return result;
            }
        }
        return null;
    }

    private List<Tree> reparent(Tree current, Tree parent) {
        List<Tree> newChildren = new ArrayList<>();
        for (Tree child : current.children) {
            if (!child.equals(parent)) {
                newChildren.add(reparent(child, current));
            }
        }
        if (parent != null) {
            newChildren.add(parent);
        }
        return newChildren;
    }

    public List<String> pathTo(String fromNode, String toNode) {
        List<String> path = new ArrayList<>();
        if (!findPath(this, fromNode, toNode, path)) {
            throw new UnsupportedOperationException("No path found");
        }
        return path;
    }

    private boolean findPath(Tree current, String fromNode, String toNode, List<String> path) {
        if (current.label.equals(fromNode)) {
            return buildPath(current, toNode, path);
        }
        for (Tree child : current.children) {
            if (findPath(child, fromNode, toNode, path)) {
                path.add(current.label);
                return true;
            }
        }
        return false;
    }

    private boolean buildPath(Tree current, String toNode, List<String> path) {
        if (current.label.equals(toNode)) {
            path.add(current.label);
            return true;
        }
        for (Tree child : current.children) {
            if (buildPath(child, toNode, path)) {
                path.add(current.label);
                return true;
            }
        }
        return false;
    }
}