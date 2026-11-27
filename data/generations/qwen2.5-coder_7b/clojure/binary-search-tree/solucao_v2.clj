(ns binary-search-tree)

(defn value [node]
  (if node
    (:value node)
    nil))

(defn singleton [v]
  {:value v :left nil :right nil})

(defn insert [node v]
  (cond
    (nil? node) (singleton v)
    (< v (value node)) (assoc node :left (insert (left node) v))
    (>= v (value node)) (assoc node :right (insert (right node) v))))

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
             (cond
               (nil? n) acc
               :else (in-order (left n) (conj (in-order (right n) acc) (value n)))))]
    (in-order node [])))

(defn from-list [lst]
  (reduce insert nil lst))