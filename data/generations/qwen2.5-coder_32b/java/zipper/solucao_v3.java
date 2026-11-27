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

    Zipper next() {
        if (right != null) {
            return new Zipper(tree, right.value, this, right.left, right.right);
        }
        return this;
    }

    Zipper prev() {
        if (left != null) {
            return new Zipper(tree, left.value, this, left.left, left.right);
        }
        return this;
    }

    Zipper up() {
        if (up != null) {
            return up;
        }
        return this;
    }

    Zipper insertBefore(Zipper newSubtree) {
        if (up == null) {
            return this;
        }
        Zipper parent = up;
        if (parent.left == this) {
            parent = parent.setLeft(newSubtree);
            newSubtree = newSubtree.setRight(this);
        } else if (parent.right == this) {
            parent = parent.setRight(newSubtree);
            newSubtree = newSubtree.setRight(this);
        }
        return newSubtree;
    }

    Zipper insertAfter(Zipper newSubtree) {
        if (up == null) {
            return this;
        }
        Zipper parent = up;
        if (parent.left == this) {
            parent = parent.setLeft(this);
            newSubtree = newSubtree.setLeft(this);
            parent = parent.setRight(newSubtree);
        } else if (parent.right == this) {
            parent = parent.setRight(this);
            newSubtree = newSubtree.setLeft(this);
            parent = parent.setRight(newSubtree);
        }
        return newSubtree;
    }

    Zipper delete() {
        if (up == null) {
            return null;
        }
        Zipper parent = up;
        if (parent.left == this) {
            parent = parent.setLeft(right);
        } else if (parent.right == this) {
            parent = parent.setRight(left);
        }
        if (right != null) {
            return right;
        }
        if (left != null) {
            return left;
        }
        return up;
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
            this.left = new BinaryTree(root.left);
        }
        if (root.right != null) {
            this.right = new BinaryTree(root.right);
        }
    }

    Zipper getRoot() {
        return new Zipper(this, value, null, left != null ? left.getRoot() : null, right != null ? right.getRoot() : null);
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