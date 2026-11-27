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
        Map<String, Tree> nodeMap = new HashMap<>();
        buildNodeMap(this, nodeMap);
        if (!nodeMap.containsKey(fromNode)) {
            throw new UnsupportedOperationException("Tree could not be reoriented");
        }
        return reorientTree(nodeMap.get(fromNode), null);
    }

    private void buildNodeMap(Tree node, Map<String, Tree> nodeMap) {
        nodeMap.put(node.label, node);
        for (Tree child : node.children) {
            buildNodeMap(child, nodeMap);
        }
    }

    private Tree reorientTree(Tree node, Tree parent) {
        List<Tree> newChildren = new ArrayList<>();
        for (Tree child : node.children) {
            if (child != parent) {
                newChildren.add(reorientTree(child, node));
            }
        }
        if (parent != null) {
            newChildren.add(parent);
        }
        return new Tree(node.label, newChildren);
    }

    public List<String> pathTo(String fromNode, String toNode) {
        List<String> path = new ArrayList<>();
        if (!findPath(this, fromNode, toNode, path)) {
            throw new UnsupportedOperationException("No path found");
        }
        Collections.reverse(path);
        return path;
    }

    private boolean findPath(Tree node, String fromNode, String toNode, List<String> path) {
        if (node == null) {
            return false;
        }
        path.add(node.label);
        if (node.label.equals(fromNode)) {
            return findPathFromStart(node, toNode, path);
        }
        for (Tree child : node.children) {
            if (findPath(child, fromNode, toNode, path)) {
                return true;
            }
        }
        path.remove(path.size() - 1);
        return false;
    }

    private boolean findPathFromStart(Tree node, String toNode, List<String> path) {
        if (node.label.equals(toNode)) {
            return true;
        }
        for (Tree child : node.children) {
            if (findPathFromStart(child, toNode, path)) {
                return true;
            }
        }
        path.remove(path.size() - 1);
        return false;
    }
}