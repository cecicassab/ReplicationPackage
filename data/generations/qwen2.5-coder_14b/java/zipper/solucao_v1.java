class Zipper {
    Zipper up;
    Zipper left;
    Zipper right;
    int value;

    Zipper(int val) {
        this.value = val;
        this.up = null;
        this.left = null;
        this.right = null;
    }

    BinaryTree toTree() {
        return new BinaryTree(this);
    }

    int getValue() {
        return this.value;
    }

    Zipper setLeft(Zipper leftChild) {
        this.left = leftChild;
        if (leftChild != null) {
            leftChild.up = this;
        }
        return this;
    }

    Zipper setRight(Zipper rightChild) {
        this.right = rightChild;
        if (rightChild != null) {
            rightChild.up = this;
        }
        return this;
    }

    void setValue(int val) {
        this.value = val;
    }
}

class BinaryTree {
    Zipper root;

    BinaryTree(int value) {
        this.root = new Zipper(value);
    }

    BinaryTree(Zipper root) {
        this.root = root;
    }

    Zipper getRoot() {
        return this.root;
    }

    String printTree() {
        StringBuilder sb = new StringBuilder();
        printTreeHelper(root, sb, 0);
        return sb.toString();
    }

    private void printTreeHelper(Zipper node, StringBuilder sb, int level) {
        if (node == null) return;
        printTreeHelper(node.right, sb, level + 1);
        for (int i = 0; i < level; i++) sb.append("  ");
        sb.append(node.value).append("\n");
        printTreeHelper(node.left, sb, level + 1);
    }
}