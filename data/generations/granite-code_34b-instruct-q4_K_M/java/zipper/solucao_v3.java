class Zipper {
    Zipper up;
    Zipper left;
    Zipper right;
    int value;

    Zipper(int val) {
        this.value = val;
    }

    BinaryTree toTree() {
        if (this.left == null && this.right == null) {
            return new BinaryTree(this.value);
        }

        BinaryTree leftTree = this.left == null ? null : this.left.toTree();
        BinaryTree rightTree = this.right == null ? null : this.right.toTree();

        return new BinaryTree(new Zipper(this.value, leftTree, rightTree));
    }

    int getValue() {
        return this.value;
    }

    Zipper setLeft(Zipper leftChild) {
        this.left = leftChild;
        return this;
    }

    Zipper setRight(Zipper rightChild) {
        this.right = rightChild;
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
        return this.root.toTree().toString();
    }
}