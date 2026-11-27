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

    Zipper(BinaryTree tree, int val, Zipper up, Zipper left, Zipper right) {
        this.tree = tree;
        this.value = val;
        this.up = up;
        this.left = left;
        this.right = right;
    }

    BinaryTree toTree() {
        return tree;
    }

    int getValue() {
        return value;
    }

    Zipper setLeft(Zipper leftChild) {
        return new Zipper(tree, value, up, leftChild, right);
    }

    Zipper setRight(Zipper rightChild) {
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
        while (current.up != null && current != current.up.left) {
            current = current.up;
        }
        return current.up;
    }

    Zipper up() {
        return up;
    }

    Zipper insertBefore(Zipper newSubtree) {
        if (up == null) {
            return this;
        }
        Zipper newUp = up.setLeft(newSubtree.setRight(this));
        return newUp.left;
    }

    Zipper insertAfter(Zipper newSubtree) {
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
            return up.setLeft(left);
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
        return printTree(root, "");
    }

    private String printTree(Zipper node, String prefix) {
        if (node == null) {
            return prefix + "null\n";
        }
        String result = prefix + node.getValue() + "\n";
        result += printTree(node.left, prefix + "L-- ");
        result += printTree(node.right, prefix + "R-- ");
        return result;
    }
}