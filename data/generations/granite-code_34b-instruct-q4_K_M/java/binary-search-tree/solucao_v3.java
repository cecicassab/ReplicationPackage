import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

class BinarySearchTree<T extends Comparable<T>> {
    private Node<T> root;

    void insert(T value) {
        if (root == null) {
            root = new Node<>(value);
        } else {
            insert(root, value);
        }
    }

    private void insert(Node<T> node, T value) {
        if (value.compareTo(node.getData()) < 0) {
            if (node.getLeft() == null) {
                node.setLeft(new Node<>(value));
            } else {
                insert(node.getLeft(), value);
            }
        } else if (value.compareTo(node.getData()) > 0) {
            if (node.getRight() == null) {
                node.setRight(new Node<>(value));
            } else {
                insert(node.getRight(), value);
            }
        }
    }

    List<T> getAsSortedList() {
        if (root == null) {
            return Collections.emptyList();
        }
        return getAsSortedList(root);
    }

    private List<T> getAsSortedList(Node<T> node) {
        List<T> sortedList = new ArrayList<>();
        if (node.getLeft() != null) {
            sortedList.addAll(getAsSortedList(node.getLeft()));
        }
        sortedList.add(node.getData());
        if (node.getRight() != null) {
            sortedList.addAll(getAsSortedList(node.getRight()));
        }
        return sortedList;
    }

    List<T> getAsLevelOrderList() {
        if (root == null) {
            return Collections.emptyList();
        }
        return getAsLevelOrderList(root);
    }

    private List<T> getAsLevelOrderList(Node<T> node) {
        List<T> levelOrderList = new ArrayList<>();
        levelOrderList.add(node.getData());
        if (node.getLeft() != null) {
            levelOrderList.addAll(getAsLevelOrderList(node.getLeft()));
        }
        if (node.getRight() != null) {
            levelOrderList.addAll(getAsLevelOrderList(node.getRight()));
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