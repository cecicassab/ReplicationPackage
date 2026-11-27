class Zipper {
    int value;
    Zipper parent;
    Zipper left;
    Zipper right;

    Zipper(int val) {
        this.value = val;
        this.parent = null;
        this.left = null;
        this.right = null;
    }

    BinaryTree toTree() {
        if (parent == null) {
            return new BinaryTree(this);
        } else {
            Zipper leftChild = left != null ? left.toTree() : null;
            Zipper rightChild = right != null ? right.toTree() : null;
            return parent.toTree().insertAfter(leftChild).insertAfter(rightChild);
        }
    }

    int getValue() {
        return value;
    }

    Zipper setLeft(Zipper leftChild) {
        if (left != null) {
            left.parent = null;
        }
        left = leftChild;
        if (leftChild != null) {
            leftChild.parent = this;
        }
        return this;
    }

    Zipper setRight(Zipper rightChild) {
        if (right != null) {
            right.parent = null;
        }
        right = rightChild;
        if (rightChild != null) {
            rightChild.parent = this;
        }
        return this;
    }

    void setValue(int val) {
        this.value = val;
    }

    Zipper prev() {
        if (parent != null && parent.left == this) {
            return parent;
        } else {
            return null;
        }
    }

    Zipper next() {
        if (parent != null && parent.right == this) {
            return parent;
        } else {
            return null;
        }
    }

    Zipper up() {
        if (parent != null) {
            return parent;
        } else {
            return null;
        }
    }

    Zipper insertBefore(Zipper subtree) {
        if (parent != null) {
            if (parent.left == this) {
                parent.setLeft(subtree);
            } else {
                parent.setRight(subtree);
            }
        }
        return subtree;
    }

    Zipper insertAfter(Zipper subtree) {
        if (parent != null) {
            if (parent.right == this) {
                parent.setRight(subtree);
            } else {
                parent.setLeft(subtree);
            }
        }
        return subtree;
    }

    Zipper delete() {
        if (parent != null) {
            if (parent.left == this) {
                parent.setLeft(null);
            } else {
                parent.setRight(null);
            }
        }
        return parent != null ? parent : null;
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
        return root.toTree().printTree();
    }
}