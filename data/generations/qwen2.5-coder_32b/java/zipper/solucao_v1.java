class Zipper {
    Zipper up;
    Zipper left;
    Zipper right;
    int value;
    BinaryTree tree;

    Zipper(int val) {
        this.value = val;
    }

    Zipper(BinaryTree tree, int val, Zipper up, Zipper left, Zipper right) {
        this.tree = tree;
        this.value = val;
        this.up = up;
        this.left = left;
        this.right = right;
    }

    BinaryTree toTree() {
        if (up == null) {
            return tree;
        }
        return up.toTree();
    }

    int getValue() {
        return value;
    }

    Zipper setLeft(Zipper leftChild) {
        if (this.left != null) {
            this.left.up = null;
        }
        leftChild.up = this;
        return new Zipper(tree, value, up, leftChild, right);
    }

    Zipper setRight(Zipper rightChild) {
        if (this.right != null) {
            this.right.up = null;
        }
        rightChild.up = this;
        return new Zipper(tree, value, up, left, rightChild);
    }

    Zipper setValue(int val) {
        return new Zipper(tree, val, up, left, right);
    }

    Zipper prev() {
        if (up == null || up.left == null || up.left == this) {
            return null;
        }
        Zipper current = up.left;
        while (current.right != null && current.right != this) {
            current = current.right;
        }
        return current;
    }

    Zipper next() {
        if (right != null) {
            Zipper current = right;
            while (current.left != null) {
                current = current.left;
            }
            return current;
        }
        Zipper current = this;
        while (current.up != null && current.up.right != current) {
            current = current.up;
        }
        return current.up != null ? current.up.right : null;
    }

    Zipper up() {
        return up;
    }

    Zipper insertBefore(Zipper newSubtree) {
        if (up == null) {
            return this;
        }
        Zipper prevZipper = prev();
        if (prevZipper != null) {
            prevZipper.setRight(newSubtree.setLeft(this));
        } else {
            up.setLeft(newSubtree.setRight(this));
        }
        return newSubtree;
    }

    Zipper insertAfter(Zipper newSubtree) {
        if (up == null) {
            return this;
        }
        Zipper nextZipper = next();
        if (nextZipper != null) {
            nextZipper.setLeft(newSubtree.setRight(this));
        } else {
            up.setRight(newSubtree.setLeft(this));
        }
        return newSubtree;
    }

    Zipper delete() {
        if (up == null) {
            return null;
        }
        Zipper nextZipper = next();
        if (nextZipper != null) {
            if (up.left == this) {
                up.setLeft(nextZipper);
            } else {
                up.setRight(nextZipper);
            }
            return nextZipper;
        }
        Zipper prevZipper = prev();
        if (prevZipper != null) {
            if (up.left == this) {
                up.setLeft(null);
            } else {
                up.setRight(null);
            }
            return prevZipper;
        }
        return up;
    }
}

class BinaryTree {
    Zipper root;

    BinaryTree(int value) {
        this.root = new Zipper(this, value, null, null, null);
    }

    BinaryTree(Zipper root) {
        this.root = root;
    }

    Zipper getRoot() {
        return root;
    }

    String printTree() {
        return printTree(root, 0);
    }

    private String printTree(Zipper node, int level) {
        if (node == null) {
            return "";
        }
        StringBuilder sb = new StringBuilder();
        sb.append("  ".repeat(level)).append(node.getValue()).append("\n");
        sb.append(printTree(node.left, level + 1));
        sb.append(printTree(node.right, level + 1));
        return sb.toString();
    }
}