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
        return value;
    }

    Zipper setLeft(Zipper leftChild) {
        Zipper newZipper = new Zipper(value);
        newZipper.left = leftChild;
        newZipper.right = right;
        newZipper.up = up;
        leftChild.up = newZipper;
        return newZipper;
    }

    Zipper setRight(Zipper rightChild) {
        Zipper newZipper = new Zipper(value);
        newZipper.left = left;
        newZipper.right = rightChild;
        newZipper.up = up;
        rightChild.up = newZipper;
        return newZipper;
    }

    void setValue(int val) {
        this.value = val;
    }
}

class BinaryTree {
    Zipper root;

    BinaryTree(int value) {
        root = new Zipper(value);
    }

    BinaryTree(Zipper root) {
        this.root = root;
    }

    Zipper getRoot() {
        return root;
    }

    String printTree() {
        StringBuilder sb = new StringBuilder();
        printTreeRecursive(root, sb, 0);
        return sb.toString();
    }

    private void printTreeRecursive(Zipper zipper, StringBuilder sb, int level) {
        if (zipper == null) {
            return;
        }
        for (int i = 0; i < level; i++) {
            sb.append("  ");
        }
        sb.append(zipper.value).append("\n");
        printTreeRecursive(zipper.left, sb, level + 1);
        printTreeRecursive(zipper.right, sb, level + 1);
    }
}