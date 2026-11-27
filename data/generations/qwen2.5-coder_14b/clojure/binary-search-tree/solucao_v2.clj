(ns binary-search-tree)

(defrecord Node [value left right])

(defn value [node]
  (:value node))

(defn singleton [v]
  (Node. v nil nil))

(defn insert [node v]
  (cond
    (nil? node) (singleton v)
    (< v (:value node)) (Node. (:value node) (insert (:left node) v) (:right node))
    :else (Node. (:value node) (:left node) (insert (:right node) v))))

(defn left [node]
  (:left node))

(defn right [node]
  (:right node))

(defn to-list [node]
  (when node
    (concat (to-list (:left node))
            [(:value node)]
            (to-list (:right node)))))

(defn from-list [lst]
  (reduce insert nil lst))