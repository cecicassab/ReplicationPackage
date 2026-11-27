import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

class BinarySearchTree<T extends Comparable<T>> {
    private final Node<T> root;

    public BinarySearchTree() {
        this.root = null;
    }

    public void insert(T value) {
        insert(value, root, null);
    }

    private void insert(T value, Node<T> node, Node<T> parent) {
        if (node == null) {
            if (parent == null) {
                root = new Node<>(value);
            } else {
                parent.setLeft(new Node<>(value));
            }
        } else if (value.compareTo(node.getData()) < 0) {
            insert(value, node.getLeft(), node);
        } else {
            insert(value, node.getRight(), node);
        }
    }

    public List<T> getAsSortedList() {
        return getAsSortedList(root);
    }

    private List<T> getAsSortedList(Node<T> node) {
        if (node == null) {
            return Collections.emptyList();
        }

        List<T> sortedList = new ArrayList<>();
        sortedList.addAll(getAsSortedList(node.getLeft()));
        sortedList.add(node.getData());
        sortedList.addAll(getAsSortedList(node.getRight()));
        return sortedList;
    }

    public List<T> getAsLevelOrderList() {
        return getAsLevelOrderList(root);
    }

    private List<T> getAsLevelOrderList(Node<T> node) {
        if (node == null) {
            return Collections.emptyList();
        }

        List<T> levelOrderList = new ArrayList<>();
        levelOrderList.add(node.getData());
        levelOrderList.addAll(getAsLevelOrderList(node.getLeft()));
        levelOrderList.addAll(getAsLevelOrderList(node.getRight()));
        return levelOrderList;
    }

    public Node<T> getRoot() {
        return root;
    }

    static class Node<T> {
        private final T data;
        private Node<T> left;
        private Node<T> right;

        public Node(T data) {
            this.data = data;
        }

        public Node<T> getLeft() {
            return left;
        }

        public void setLeft(Node<T> left) {
            this.left = left;
        }

        public Node<T> getRight() {
            return right;
        }

        public void setRight(Node<T> right) {
            this.right = right;
        }

        public T getData() {
            return data;
        }
    }
}