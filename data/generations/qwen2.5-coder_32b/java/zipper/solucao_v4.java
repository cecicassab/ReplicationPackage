class Zipper {
    Zipper up;
    Zipper left;
    Zipper right;
    int value;
    BinaryTree tree;

    Zipper(int val) {
        this.value = val;
        this.tree = new BinaryTree(this);
    }

    BinaryTree toTree() {
        Zipper current = this;
        while (current.up != null) {
            current = current.up;
        }
        return current.tree;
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

    Zipper prev() {
        if (this.up == null) return null;
        Zipper current = this.up.left;
        while (current != null && current.right != this) {
            current = current.right;
        }
        return current;
    }

    Zipper next() {
        if (this.up == null) return null;
        Zipper current = this.up.right;
        while (current != null && current.left != this) {
            current = current.left;
        }
        return current;
    }

    Zipper up() {
        return this.up;
    }

    Zipper set_value(int val) {
        Zipper newZipper = new Zipper(val);
        newZipper.left = this.left;
        newZipper.right = this.right;
        if (this.left != null) {
            this.left.up = newZipper;
        }
        if (this.right != null) {
            this.right.up = newZipper;
        }
        if (this.up != null) {
            if (this.up.left == this) {
                this.up.setLeft(newZipper);
            } else {
                this.up.setRight(newZipper);
            }
        }
        return newZipper;
    }

    Zipper insert_before(Zipper subtree) {
        if (this.up == null) return this;
        if (this.up.left == this) {
            this.up.setLeft(subtree);
            subtree.setRight(this);
        } else {
            Zipper prev = this.prev();
            if (prev != null) {
                prev.setRight(subtree);
                subtree.setRight(this);
            } else {
                this.up.setLeft(subtree);
                subtree.setRight(this);
            }
        }
        return subtree;
    }

    Zipper insert_after(Zipper subtree) {
        if (this.up == null) return this;
        if (this.up.right == this) {
            this.up.setRight(subtree);
            subtree.setLeft(this);
        } else {
            Zipper next = this.next();
            if (next != null) {
                next.setLeft(subtree);
                subtree.setLeft(this);
            } else {
                this.up.setRight(subtree);
                subtree.setLeft(this);
            }
        }
        return subtree;
    }

    Zipper delete() {
        if (this.up == null) return null;
        Zipper next = this.next();
        Zipper prev = this.prev();
        if (next != null) {
            if (this.up.left == this) {
                this.up.setLeft(next);
            } else {
                this.up.setRight(next);
            }
            next.setLeft(prev);
            if (prev != null) {
                prev.setRight(next);
            }
        } else if (prev != null) {
            if (this.up.left == this) {
                this.up.setLeft(prev);
            } else {
                this.up.setRight(prev);
            }
            prev.setRight(null);
        } else {
            if (this.up.left == this) {
                this.up.setLeft(null);
            } else {
                this.up.setRight(null);
            }
        }
        return this.up;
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
        return printTree(this.root, "");
    }

    private String printTree(Zipper node, String prefix) {
        if (node == null) {
            return prefix + "null\n";
        }
        StringBuilder sb = new StringBuilder();
        sb.append(prefix).append(node.getValue()).append("\n");
        sb.append(printTree(node.left, prefix + "L-"));
        sb.append(printTree(node.right, prefix + "R-"));
        return sb.toString();
    }
}