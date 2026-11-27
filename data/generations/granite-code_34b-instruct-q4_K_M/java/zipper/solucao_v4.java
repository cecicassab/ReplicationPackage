class Zipper {
    Zipper up;
    Zipper left;
    Zipper right;

    Zipper(int val) {
        this.value = val;
    }

    BinaryTree toTree() {
        if (this.left == null && this.right == null) {
            return new BinaryTree(this.value);
        }

        BinaryTree leftTree = this.left == null ? null : this.left.toTree();
        BinaryTree rightTree = this.right == null ? null : this.right.toTree();

        return new BinaryTree(this.value, leftTree, rightTree);
    }

    int getValue() {
        return this.value;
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
    BinaryTree left;
    BinaryTree right;
    int value;

    BinaryTree(int value) {
        this.value = value;
    }

    BinaryTree(Zipper root) {
        this.value = root.getValue();
        this.left = root.left == null ? null : new BinaryTree(root.left);
        this.right = root.right == null ? null : new BinaryTree(root.right);
    }

    Zipper getRoot() {
        Zipper root = new Zipper(this.value);
        if (this.left != null) {
            root.setLeft(this.left.getRoot());
        }
        if (this.right != null) {
            root.setRight(this.right.getRoot());
        }
        return root;
    }

    String printTree() {
        String leftTree = this.left == null ? "" : this.left.printTree();
        String rightTree = this.right == null ? "" : this.right.printTree();
        return String.format("Value: %d, Left: %s, Right: %s", this.value, leftTree, rightTree);
    }
}