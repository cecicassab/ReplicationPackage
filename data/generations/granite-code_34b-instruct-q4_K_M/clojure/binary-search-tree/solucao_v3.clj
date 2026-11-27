(ns binary-search-tree)

(defn value [node]
  (:value node))

(defn singleton [value]
  {:value value
   :left nil
   :right nil})

(defn insert [node value]
  (cond
    (nil? node) (singleton value)
    (< value (value node)) (assoc node :left (insert (:left node) value))
    (> value (value node)) (assoc node :right (insert (:right node) value))
    :else node))

(defn left [node]
  (:left node))

(defn right [node]
  (:right node))

(defn to-list [node]
  (if (nil? node)
    '()
    (concat (to-list (:left node))
            [(value node)]
            (to-list (:right node)))))

(defn from-list [list]
  (reduce insert nil list))