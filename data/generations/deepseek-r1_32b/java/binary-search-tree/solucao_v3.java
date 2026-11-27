import java.util.ArrayList;
import java.util.LinkedList;
import java.util.List;
import java.util.Queue;

class BinarySearchTree<T extends Comparable<T>> {
    private Node<T> root;

    void insert(T value) {
        if (root == null) {
            root = new Node<>(value);
            return;
        }
        Node<T> current = root;
        while (true) {
            int cmp = value.compareTo(current.getData());
            if (cmp <= 0) {
                if (current.getLeft() == null) {
                    current.setLeft(new Node<>(value));
                    break;
                } else {
                    current = current.getLeft();
                }
            } else {
                if (current.getRight() == null) {
                    current.setRight(new Node<>(value));
                    break;
                } else {
                    current = current.getRight();
                }
            }
        }
    }

    List<T> getAsSortedList() {
        List<T> list = new ArrayList<>();
        inOrderTraversal(root, list);
        return list;
    }

    private void inOrderTraversal(Node<T> node, List<T> list) {
        if (node == null) {
            return;
        }
        inOrderTraversal(node.getLeft(), list);
        list.add(node.getData());
        inOrderTraversal(node.getRight(), list);
    }

    List<T> getAsLevelOrderList() {
        List<T> list = new ArrayList<>();
        if (root == null) {
            return list;
        }
        Queue<Node<T>> queue = new LinkedList<>();
        queue.add(root);
        while (!queue.isEmpty()) {
            Node<T> current = queue.poll();
            list.add(current.getData());
            if (current.getLeft() != null) {
                queue.add(current.getLeft());
            }
            if (current.getRight() != null) {
                queue.add(current.getRight());
            }
        }
        return list;
    }

    Node<T> getRoot() {
        return root;
    }

    static class Node<T> {
        private T data;
        private Node<T> left;
        private Node<T> right;

        public Node(T data) {
            this.data = data;
            left = null;
            right = null;
        }

        public Node<T> getLeft() {
            return left;
        }

        public Node<T> getRight() {
            return right;
        }

        public T getData() {
            return data;
        }

        public void setLeft(Node<T> left) {
            this.left = left;
        }

        public void setRight(Node<T> right) {
            this.right = right;
        }
    }
}