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
        Tree found = findNode(this, fromNode);
        if (found == null) {
            throw new UnsupportedOperationException("Tree could not be reoriented");
        }
        return reorientTree(found);
    }

    private Tree findNode(Tree node, String label) {
        if (node.label.equals(label)) {
            return node;
        }
        for (Tree child : node.children) {
            Tree result = findNode(child, label);
            if (result != null) {
                return result;
            }
        }
        return null;
    }

    private Tree reorientTree(Tree node) {
        Tree newRoot = new Tree(node.label);
        for (Tree child : node.children) {
            Tree newChild = reorientTree(child);
            newChild.children.add(new Tree(node.label));
            newRoot.children.add(newChild);
        }
        return newRoot;
    }

    public List<String> pathTo(String fromNode, String toNode) {
        List<String> pathFromRootToFromNode = findPath(this, fromNode);
        List<String> pathFromRootToToNode = findPath(this, toNode);
        if (pathFromRootToFromNode == null || pathFromRootToToNode == null) {
            throw new UnsupportedOperationException("No path found");
        }
        List<String> commonAncestors = findCommonAncestors(pathFromRootToFromNode, pathFromRootToToNode);
        int commonIndex = commonAncestors.size() - 1;
        List<String> path = new ArrayList<>(pathFromRootToFromNode.subList(0, commonIndex + 1));
        Collections.reverse(path);
        path.addAll(pathFromRootToToNode.subList(commonIndex + 1, pathFromRootToToNode.size()));
        return path;
    }

    private List<String> findPath(Tree node, String label) {
        if (node.label.equals(label)) {
            return Collections.singletonList(label);
        }
        for (Tree child : node.children) {
            List<String> path = findPath(child, label);
            if (path != null) {
                path.add(0, node.label);
                return path;
            }
        }
        return null;
    }

    private List<String> findCommonAncestors(List<String> path1, List<String> path2) {
        List<String> commonAncestors = new ArrayList<>();
        int i = 0, j = 0;
        while (i < path1.size() && j < path2.size() && path1.get(i).equals(path2.get(j))) {
            commonAncestors.add(path1.get(i));
            i++;
            j++;
        }
        return commonAncestors;
    }
}