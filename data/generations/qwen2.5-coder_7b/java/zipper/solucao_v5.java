class Zipper {
    private BinaryTree tree;
    private Zipper parent;
    private Zipper left;
    private Zipper right;
    private boolean isLeft;

    Zipper(BinaryTree tree, Zipper parent, Zipper left, Zipper right, boolean isLeft) {
        this.tree = tree;
        this.parent = parent;
        this.left = left;
        this.right = right;
        this.isLeft = isLeft;
    }

    Zipper(int val) {
        this(new BinaryTree(val), null, null, null, false);
    }

    BinaryTree toTree() {
        if (parent == null) {
            return tree;
        } else if (isLeft) {
            parent.setLeft(this);
        } else {
            parent.setRight(this);
        }
        return parent.toTree();
    }

    int getValue() {
        return tree.value;
    }

    Zipper setLeft(Zipper leftChild) {
        tree.left = leftChild == null ? null : leftChild.toTree();
        return this;
    }

    Zipper setRight(Zipper rightChild) {
        tree.right = rightChild == null ? null : rightChild.toTree();
        return this;
    }

    void setValue(int val) {
        tree.value = val;
    }

    Zipper prev() {
        if (parent == null) {
            return this;
        } else if (isLeft) {
            return parent;
        } else {
            Zipper prevParent = parent.parent;
            if (prevParent == null) {
                return this;
            } else if (parent == prevParent.right) {
                return prevParent.prev();
            } else {
                return prevParent;
            }
        }
    }

    Zipper next() {
        if (parent == null) {
            return this;
        } else if (!isLeft) {
            return parent;
        } else {
            Zipper nextParent = parent.parent;
            if (nextParent == null) {
                return this;
            } else if (parent == nextParent.left) {
                return nextParent.next();
            } else {
                return nextParent;
            }
        }
    }

    Zipper up() {
        if (parent == null) {
            return this;
        } else {
            return parent;
        }
    }

    Zipper insertBefore(Zipper newChild) {
        newChild.setLeft(this.left);
        newChild.setRight(this);
        this.left = newChild;
        this.isLeft = true;
        return newChild;
    }

    Zipper insertAfter(Zipper newChild) {
        newChild.setLeft(this);
        newChild.setRight(this.right);
        this.right = newChild;
        this.isLeft = false;
        return newChild;
    }

    Zipper delete() {
        if (parent == null) {
            return this;
        } else if (isLeft) {
            parent.setLeft(this.left);
        } else {
            parent.setRight(this.right);
        }
        return parent.delete();
    }
}

class BinaryTree {
    int value;
    BinaryTree left;
    BinaryTree right;

    BinaryTree(int value) {
        this.value = value;
        this.left = null;
        this.right = null;
    }

    BinaryTree(Zipper root) {
        this.value = root.getValue();
        this.left = root.left == null ? null : new BinaryTree(root.left);
        this.right = root.right == null ? null : new BinaryTree(root.right);
    }

    Zipper getRoot() {
        return new Zipper(this, null, null, null, false);
    }

    String printTree() {
        return printTreeHelper(this, 0);
    }

    private String printTreeHelper(BinaryTree node, int level) {
        if (node == null) {
            return "";
        }
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < level; i++) {
            sb.append("  ");
        }
        sb.append(node.value).append("\n");
        sb.append(printTreeHelper(node.left, level + 1));
        sb.append(printTreeHelper(node.right, level + 1));
        return sb.toString();
    }
}