class Zipper {
    Zipper up;
    Zipper left;
    Zipper right;
    int value;

    Zipper(int val) {
        value = val;
    }

    BinaryTree toTree() {
        return new BinaryTree(this);
    }

    int getValue() {
        return value;
    }

    Zipper setLeft(Zipper leftChild) {
        left = leftChild;
        return this;
    }

    Zipper setRight(Zipper rightChild) {
        right = rightChild;
        return this;
    }

    void setValue(int val) {
        value = val;
    }
}

class BinaryTree {
    Zipper root;

    BinaryTree(int value) {
        root = new Zipper(value);
    }

    BinaryTree(Zipper root) {
        this.root = root;
    }

    Zipper getRoot() {
        return root;
    }

    String printTree() {
        return printTree(root, 0);
    }

    private String printTree(Zipper node, int level) {
        if (node == null) {
            return "";
        }

        StringBuilder sb = new StringBuilder();
        sb.append("  ".repeat(level)).append(node.getValue()).append("\n");
        sb.append(printTree(node.left, level + 1));
        sb.append(printTree(node.right, level + 1));

        return sb.toString();
    }
}