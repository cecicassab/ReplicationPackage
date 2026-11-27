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
        return printTreeHelper(root, "");
    }

    private String printTreeHelper(Zipper node, String prefix) {
        if (node == null) {
            return "";
        }
        String result = prefix + node.value + "\n";
        result += printTreeHelper(node.left, prefix + "  ");
        result += printTreeHelper(node.right, prefix + "  ");
        return result;
    }

    private Zipper root;
}