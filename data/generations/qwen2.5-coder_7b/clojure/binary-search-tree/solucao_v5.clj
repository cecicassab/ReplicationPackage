(ns binary-search-tree)

(defn value [node]
  (if node
    (:value node)
    nil))

(defn singleton [v]
  {:value v, :left nil, :right nil})

(defn insert [node v]
  (if node
    (if (< v (value node))
      (assoc node :left (insert (left node) v))
      (assoc node :right (insert (right node) v)))
    (singleton v)))

(defn left [node]
  (if node
    (:left node)
    nil))

(defn right [node]
  (if node
    (:right node)
    nil))

(defn to-list [node]
  (letfn [(in-order [n acc]
             (if n
               (in-order (left n) (conj acc (value n)))
               acc))]
    (in-order node [])))

(defn from-list [lst]
  (reduce insert nil lst))