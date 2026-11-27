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
        return new BinaryTree(this);
    }

    int getValue() {
        return this.value;
    }

    Zipper setLeft(Zipper leftChild) {
        this.left = leftChild;
        if (leftChild != null) {
            leftChild.parent = this;
        }
        return this;
    }

    Zipper setRight(Zipper rightChild) {
        this.right = rightChild;
        if (rightChild != null) {
            rightChild.parent = this;
        }
        return this;
    }

    void setValue(int val) {
        this.value = val;
    }

    Zipper up() {
        if (this.parent != null) {
            return this.parent;
        }
        return null;
    }

    Zipper prev() {
        if (this.parent != null) {
            Zipper prev = this.parent.left;
            if (prev != this) {
                while (prev.right != null && prev.right != this) {
                    prev = prev.right;
                }
                return prev;
            }
        }
        return null;
    }

    Zipper next() {
        if (this.parent != null) {
            Zipper next = this.parent.right;
            if (next != this) {
                while (next.left != null && next.left != this) {
                    next = next.left;
                }
                return next;
            }
        }
        return null;
    }

    Zipper insertBefore(Zipper newChild) {
        if (this.parent != null) {
            if (this == this.parent.left) {
                this.parent.setLeft(newChild);
                newChild.setRight(this);
            } else {
                this.parent.setRight(newChild);
                newChild.setLeft(this);
            }
        }
        return newChild;
    }

    Zipper insertAfter(Zipper newChild) {
        if (this.parent != null) {
            if (this == this.parent.left) {
                this.parent.setLeft(newChild);
                newChild.setLeft(this);
            } else {
                this.parent.setRight(newChild);
                newChild.setRight(this);
            }
        }
        return newChild;
    }

    Zipper delete() {
        if (this.parent != null) {
            if (this == this.parent.left) {
                this.parent.setLeft(null);
            } else {
                this.parent.setRight(null);
            }
        }
        if (this.prev() != null) {
            return this.prev();
        } else if (this.next() != null) {
            return this.next();
        } else {
            return this.up();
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
        return this.root;
    }

    String printTree() {
        return printTreeHelper(this.root, 0);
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