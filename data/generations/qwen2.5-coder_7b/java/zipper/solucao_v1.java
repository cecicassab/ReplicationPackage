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
            if (parent.left == this) {
                parent.left = null;
            } else {
                parent.right = null;
            }
            BinaryTree tree = parent.toTree();
            if (parent.left == null) {
                parent.left = this;
            } else {
                parent.right = this;
            }
            return tree;
        }
    }

    int getValue() {
        return value;
    }

    Zipper setLeft(Zipper leftChild) {
        if (left != null) {
            left.parent = null;
        }
        leftChild.parent = this;
        leftChild.right = this.left;
        if (this.left != null) {
            this.left.parent = leftChild;
        }
        this.left = leftChild;
        return this;
    }

    Zipper setRight(Zipper rightChild) {
        if (right != null) {
            right.parent = null;
        }
        rightChild.parent = this;
        rightChild.left = this.right;
        if (this.right != null) {
            this.right.parent = rightChild;
        }
        this.right = rightChild;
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

    Zipper insertBefore(Zipper newSubtree) {
        if (parent != null) {
            if (parent.left == this) {
                parent.left = newSubtree;
            } else {
                parent.right = newSubtree;
            }
            newSubtree.parent = parent;
            newSubtree.right = this;
            this.parent = newSubtree;
            return newSubtree;
        } else {
            return this;
        }
    }

    Zipper insertAfter(Zipper newSubtree) {
        if (parent != null) {
            if (parent.right == this) {
                parent.right = newSubtree;
            } else {
                parent.left = newSubtree;
            }
            newSubtree.parent = parent;
            newSubtree.left = this;
            this.parent = newSubtree;
            return newSubtree;
        } else {
            return this;
        }
    }

    Zipper delete() {
        if (parent != null) {
            if (parent.left == this) {
                parent.left = null;
            } else {
                parent.right = null;
            }
            if (this.left != null) {
                this.left.parent = parent;
                parent.right = this.left;
            }
            if (this.right != null) {
                this.right.parent = parent;
                parent.left = this.right;
            }
            return parent;
        } else {
            return null;
        }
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
        return printTreeHelper(root, 0);
    }

    private String printTreeHelper(Zipper node, int level) {
        if (node == null) {
            return "";
        }
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < level; i++) {
            sb.append("  ");
        }
        sb.append(node.getValue()).append("\n");
        sb.append(printTreeHelper(node.left, level + 1));
        sb.append(printTreeHelper(node.right, level + 1));
        return sb.toString();
    }
}