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
        if (!findNode(this, fromNode).isPresent()) {
            throw new UnsupportedOperationException("Tree could not be reoriented");
        }
        return reorientTree(this, fromNode);
    }

    private Optional<Tree> findNode(Tree tree, String label) {
        if (tree.label.equals(label)) {
            return Optional.of(tree);
        }
        for (Tree child : tree.children) {
            Optional<Tree> found = findNode(child, label);
            if (found.isPresent()) {
                return found;
            }
        }
        return Optional.empty();
    }

    private Tree reorientTree(Tree tree, String fromNode) {
        if (tree.label.equals(fromNode)) {
            return new Tree(tree.label, new ArrayList<>());
        }
        for (Tree child : tree.children) {
            if (child.label.equals(fromNode)) {
                Tree newRoot = new Tree(fromNode, new ArrayList<>());
                newRoot.children.add(new Tree(tree.label, new ArrayList<>()));
                for (Tree sibling : tree.children) {
                    if (!sibling.label.equals(fromNode)) {
                        newRoot.children.get(0).children.add(reorientTree(sibling, fromNode));
                    }
                }
                return newRoot;
            } else {
                Tree orientedChild = reorientTree(child, fromNode);
                if (!orientedChild.label.equals(child.label)) {
                    Tree newRoot = new Tree(fromNode, new ArrayList<>());
                    newRoot.children.add(orientedChild);
                    newRoot.children.get(0).children.add(new Tree(tree.label, new ArrayList<>()));
                    for (Tree sibling : tree.children) {
                        if (sibling != child) {
                            newRoot.children.get(0).children.get(0).children.add(reorientTree(sibling, fromNode));
                        }
                    }
                    return newRoot;
                }
            }
        }
        return tree;
    }

    public List<String> pathTo(String fromNode, String toNode) {
        List<String> path = new ArrayList<>();
        if (!findNode(this, fromNode).isPresent() || !findNode(this, toNode).isPresent()) {
            throw new UnsupportedOperationException("No path found");
        }
        findPath(this, fromNode, toNode, path);
        return path;
    }

    private boolean findPath(Tree tree, String fromNode, String toNode, List<String> path) {
        if (tree.label.equals(toNode)) {
            path.add(tree.label);
            return true;
        }
        for (Tree child : tree.children) {
            if (findPath(child, fromNode, toNode, path)) {
                path.add(tree.label);
                return true;
            }
        }
        return false;
    }
}