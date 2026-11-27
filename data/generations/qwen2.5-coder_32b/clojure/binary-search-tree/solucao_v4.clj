(ns binary-search-tree)

(defn value [node]
  (:value node))

(defn singleton [v]
  {:value v :left nil :right nil})

(defn insert [node v]
  (cond
    (nil? node) (singleton v)
    (< v (:value node)) (assoc node :left (insert (:left node) v))
    :else (assoc node :right (insert (:right node) v))))

(defn left [node]
  (:left node))

(defn right [node]
  (:right node))

(defn to-list [node]
  (if (nil? node)
    []
    (concat (to-list (:left node))
            [(:value node)]
            (to-list (:right node)))))

(defn from-list [lst]
  (reduce insert nil lst))