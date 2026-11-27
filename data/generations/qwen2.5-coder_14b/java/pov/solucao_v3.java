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
        Optional<Tree> foundNode = findNode(this, fromNode);
        if (!foundNode.isPresent()) {
            throw new UnsupportedOperationException("Tree could not be reoriented");
        }
        Tree node = foundNode.get();
        Tree newRoot = new Tree(node.label);
        reorientTree(node, this, newRoot);
        return newRoot;
    }

    private Optional<Tree> findNode(Tree current, String target) {
        if (current.label.equals(target)) {
            return Optional.of(current);
        }
        for (Tree child : current.children) {
            Optional<Tree> found = findNode(child, target);
            if (found.isPresent()) {
                return found;
            }
        }
        return Optional.empty();
    }

    private void reorientTree(Tree current, Tree oldParent, Tree newParent) {
        for (Tree child : current.children) {
            if (!child.equals(oldParent)) {
                reorientTree(child, current, newParent);
                newParent.children.add(child);
            }
        }
    }

    public List<String> pathTo(String fromNode, String toNode) {
        Optional<Tree> from = findNode(this, fromNode);
        Optional<Tree> to = findNode(this, toNode);
        if (!from.isPresent() || !to.isPresent()) {
            throw new UnsupportedOperationException("No path found");
        }
        List<String> pathFrom = findPath(from.get(), toNode);
        List<String> pathTo = findPath(to.get(), fromNode);
        if (pathFrom != null) {
            return pathFrom;
        } else if (pathTo != null) {
            Collections.reverse(pathTo);
            return pathTo;
        } else {
            throw new UnsupportedOperationException("No path found");
        }
    }

    private List<String> findPath(Tree current, String target) {
        if (current.label.equals(target)) {
            return Collections.singletonList(target);
        }
        for (Tree child : current.children) {
            List<String> path = findPath(child, target);
            if (path != null) {
                path.add(0, current.label);
                return path;
            }
        }
        return null;
    }
}