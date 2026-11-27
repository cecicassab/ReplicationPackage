class Zipper {
    Zipper up;
    Zipper left;
    Zipper right;

    Zipper(int val) {
        this.value = val;
    }

    BinaryTree toTree() {
        return new BinaryTree(this);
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
        return printTree(root, 0);
    }

    private String printTree(Zipper node, int level) {
        if (node == null) {
            return "";
        }

        String leftTree = printTree(node.left, level + 1);
        String rightTree = printTree(node.right, level + 1);

        return String.format("%s%s\n%s", leftTree, node.value, rightTree);
    }
}