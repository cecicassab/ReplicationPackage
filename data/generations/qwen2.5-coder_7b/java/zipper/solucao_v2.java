class Zipper {
    private int value;
    private Zipper parent;
    private List<Zipper> children;
    private int focusIndex;

    Zipper(int val) {
        this.value = val;
        this.parent = null;
        this.children = new ArrayList<>();
        this.focusIndex = 0;
    }

    BinaryTree toTree() {
        return new BinaryTree(this);
    }

    int getValue() {
        return value;
    }

    Zipper setLeft(Zipper leftChild) {
        if (focusIndex > 0) {
            children.set(focusIndex - 1, leftChild);
            leftChild.parent = this;
            leftChild.focusIndex = focusIndex - 1;
        }
        return this;
    }

    Zipper setRight(Zipper rightChild) {
        if (focusIndex < children.size()) {
            children.set(focusIndex, rightChild);
            rightChild.parent = this;
            rightChild.focusIndex = focusIndex;
        }
        return this;
    }

    void setValue(int val) {
        this.value = val;
    }

    Zipper prev() {
        if (parent != null && focusIndex > 0) {
            focusIndex--;
            return parent;
        }
        return this;
    }

    Zipper next() {
        if (parent != null && focusIndex < parent.children.size() - 1) {
            focusIndex++;
            return parent;
        }
        return this;
    }

    Zipper up() {
        if (parent != null) {
            parent.focusIndex = children.indexOf(this);
            return parent;
        }
        return this;
    }

    Zipper insertBefore(Zipper newChild) {
        children.add(focusIndex, newChild);
        newChild.parent = this;
        newChild.focusIndex = focusIndex;
        return this;
    }

    Zipper insertAfter(Zipper newChild) {
        children.add(focusIndex + 1, newChild);
        newChild.parent = this;
        newChild.focusIndex = focusIndex + 1;
        return this;
    }

    Zipper delete() {
        if (parent != null) {
            parent.children.remove(focusIndex);
            if (focusIndex > 0) {
                focusIndex--;
            } else if (focusIndex < parent.children.size() - 1) {
                focusIndex++;
            } else {
                focusIndex = 0;
            }
            return parent;
        }
        return this;
    }
}

class BinaryTree {
    private Zipper root;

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
        for (Zipper child : node.children) {
            sb.append(printTreeHelper(child, level + 1));
        }
        return sb.toString();
    }
}