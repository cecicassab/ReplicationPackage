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
            Optional<Tree> result = findNode(child, target);
            if (result.isPresent()) {
                return result;
            }
        }
        return Optional.empty();
    }

    private void reorientTree(Tree current, Tree original, Tree newRoot) {
        for (Tree child : current.children) {
            if (!child.equals(original)) {
                Tree newChild = new Tree(child.label);
                newRoot.children.add(newChild);
                reorientTree(child, current, newChild);
            }
        }
    }

    public List<String> pathTo(String fromNode, String toNode) {
        Optional<Tree> from = findNode(this, fromNode);
        Optional<Tree> to = findNode(this, toNode);
        if (!from.isPresent() || !to.isPresent()) {
            throw new UnsupportedOperationException("No path found");
        }
        List<String> pathFrom = new ArrayList<>();
        List<String> pathTo = new ArrayList<>();
        findPath(this, fromNode, pathFrom);
        findPath(this, toNode, pathTo);
        int commonAncestorIndex = -1;
        for (int i = 0; i < pathFrom.size() && i < pathTo.size(); i++) {
            if (!pathFrom.get(i).equals(pathTo.get(i))) {
                break;
            }
            commonAncestorIndex = i;
        }
        List<String> path = new ArrayList<>(pathFrom.subList(0, commonAncestorIndex + 1));
        Collections.reverse(pathTo.subList(commonAncestorIndex + 1, pathTo.size()));
        path.addAll(pathTo.subList(commonAncestorIndex + 1, pathTo.size()));
        return path;
    }

    private boolean findPath(Tree current, String target, List<String> path) {
        if (current.label.equals(target)) {
            path.add(current.label);
            return true;
        }
        for (Tree child : current.children) {
            if (findPath(child, target, path)) {
                path.add(current.label);
                return true;
            }
        }
        return false;
    }
}