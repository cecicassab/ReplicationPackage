class Zipper {
    Zipper up;
    Zipper left;
    Zipper right;

    Zipper(int val) {
        this.value = val;
    }

    BinaryTree toTree() {
        BinaryTree tree = new BinaryTree(this.value);
        if (this.left != null) {
            tree.setLeft(this.left.toTree());
        }
        if (this.right != null) {
            tree.setRight(this.right.toTree());
        }
        return tree;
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
    BinaryTree left;
    BinaryTree right;
    int value;

    BinaryTree(int value) {
        this.value = value;
    }

    BinaryTree(Zipper root) {
        this.value = root.getValue();
        if (root.left != null) {
            this.left = new BinaryTree(root.left);
        }
        if (root.right != null) {
            this.right = new BinaryTree(root.right);
        }
    }

    Zipper getRoot() {
        Zipper zipper = new Zipper(this.value);
        if (this.left != null) {
            zipper.setLeft(this.left.getRoot());
        }
        if (this.right != null) {
            zipper.setRight(this.right.getRoot());
        }
        return zipper;
    }

    String printTree() {
        String leftTree = this.left == null ? "" : this.left.printTree();
        String rightTree = this.right == null ? "" : this.right.printTree();
        return leftTree + this.value + rightTree;
    }
}