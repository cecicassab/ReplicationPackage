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
        return this.value;
    }

    Zipper setLeft(Zipper leftChild) {
        Zipper newZipper = new Zipper(this.value);
        newZipper.left = leftChild;
        newZipper.right = this.right;
        newZipper.up = this.up;
        return newZipper;
    }

    Zipper setRight(Zipper rightChild) {
        Zipper newZipper = new Zipper(this.value);
        newZipper.left = this.left;
        newZipper.right = rightChild;
        newZipper.up = this.up;
        return newZipper;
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
        // Implementation for printing the tree (optional)
        return "";
    }
}