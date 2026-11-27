import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

class BinarySearchTree<T extends Comparable<T>> {

    private Node<T> root;

    void insert(T value) {
        root = insert(root, value);
    }

    private Node<T> insert(Node<T> node, T value) {
        if (node == null) {
            return new Node<>(value);
        }

        if (value.compareTo(node.getData()) < 0) {
            node.setLeft(insert(node.getLeft(), value));
        } else if (value.compareTo(node.getData()) > 0) {
            node.setRight(insert(node.getRight(), value));
        }

        return node;
    }

    List<T> getAsSortedList() {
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

    List<T> getAsLevelOrderList() {
        if (root == null) {
            return Collections.emptyList();
        }

        List<T> levelOrderList = new ArrayList<>();
        List<Node<T>> nodes = new ArrayList<>();
        nodes.add(root);

        while (!nodes.isEmpty()) {
            Node<T> node = nodes.remove(0);
            levelOrderList.add(node.getData());

            if (node.getLeft() != null) {
                nodes.add(node.getLeft());
            }

            if (node.getRight() != null) {
                nodes.add(node.getRight());
            }
        }

        return levelOrderList;
    }

    Node<T> getRoot() {
        return root;
    }

    static class Node<T> {

        private Node<T> left;
        private Node<T> right;
        private T data;

        Node(T data) {
            this.data = data;
        }

        Node<T> getLeft() {
            return left;
        }

        void setLeft(Node<T> left) {
            this.left = left;
        }

        Node<T> getRight() {
            return right;
        }

        void setRight(Node<T> right) {
            this.right = right;
        }

        T getData() {
            return data;
        }

    }
}