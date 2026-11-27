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
        throw new UnsupportedOperationException("Please implement the BinaryTree(int) constructor.");
    }

    BinaryTree(Zipper root) {
        // Assuming the root zipper is already properly set up
    }

    Zipper getRoot() {
        throw new UnsupportedOperationException("Please implement the BinaryTree.getRoot() method.");
    }

    String printTree() {
        throw new UnsupportedOperationException("Please implement the BinaryTree.printTree() method.");
    }
}