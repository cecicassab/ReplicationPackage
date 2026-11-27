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
        } else {
            return up.toTree();
        }
    }

    int getValue() {
        return value;
    }

    Zipper setLeft(Zipper leftChild) {
        Zipper newZipper = new Zipper(tree, value, up, leftChild, right);
        if (leftChild != null) {
            leftChild.up = newZipper;
        }
        return newZipper;
    }

    Zipper setRight(Zipper rightChild) {
        Zipper newZipper = new Zipper(tree, value, up, left, rightChild);
        if (rightChild != null) {
            rightChild.up = newZipper;
        }
        return newZipper;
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

    Zipper set_value(int val) {
        return setValue(val);
    }

    Zipper insert_before(Zipper newSubtree) {
        if (up == null) {
            return this;
        }
        Zipper newUp = up.setLeft(newSubtree.setRight(this));
        return newUp.left;
    }

    Zipper insert_after(Zipper newSubtree) {
        if (up == null) {
            return this;
        }
        Zipper newUp = up.setRight(newSubtree.setLeft(this));
        return newUp.right;
    }

    Zipper delete() {
        if (up == null) {
            return null;
        }
        if (right != null) {
            return up.setLeft(right);
        }
        if (left != null) {
            return up.setRight(left);
        }
        return up.deleteChild(this);
    }

    private Zipper deleteChild(Zipper child) {
        if (left == child) {
            return setLeft(null);
        }
        if (right == child) {
            return setRight(null);
        }
        return this;
    }
}

class BinaryTree {
    int value;
    BinaryTree left;
    BinaryTree right;

    BinaryTree(int value) {
        this.value = value;
    }

    BinaryTree(Zipper root) {
        this.value = root.value;
        if (root.left != null) {
            this.left = root.left.toTree();
        }
        if (root.right != null) {
            this.right = root.right.toTree();
        }
    }

    Zipper getRoot() {
        return new Zipper(this, value, null, left != null ? new Zipper(left) : null, right != null ? new Zipper(right) : null);
    }

    String printTree() {
        return printTreeHelper(this, "");
    }

    private String printTreeHelper(BinaryTree node, String prefix) {
        if (node == null) {
            return prefix + "null\n";
        }
        String result = prefix + node.value + "\n";
        result += printTreeHelper(node.left, prefix + "L-- ");
        result += printTreeHelper(node.right, prefix + "R-- ");
        return result;
    }
}