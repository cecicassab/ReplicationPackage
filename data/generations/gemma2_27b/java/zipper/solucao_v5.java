class Zipper {
    Zipper up;
    Zipper left;
    Zipper right;
    int value;

    Zipper(int val) {
        this.value = val;
    }

    BinaryTree toTree() {
        Zipper current = this;
        while (current.up != null) {
            current = current.up;
        }
        return new BinaryTree(current);
    }

    int getValue() {
        return value;
    }

    Zipper setLeft(Zipper leftChild) {
        this.left = leftChild;
        leftChild.up = this;
        return this;
    }

    Zipper setRight(Zipper rightChild) {
        this.right = rightChild;
        rightChild.up = this;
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
        return root;
    }

    String printTree() {
        StringBuilder sb = new StringBuilder();
        printTreeRecursive(root, sb, 0);
        return sb.toString();
    }

    private void printTreeRecursive(Zipper node, StringBuilder sb, int level) {
        if (node == null) {
            return;
        }
        for (int i = 0; i < level; i++) {
            sb.append("  ");
        }
        sb.append(node.value).append("\n");
        printTreeRecursive(node.left, sb, level + 1);
        printTreeRecursive(node.right, sb, level + 1);
    }
}