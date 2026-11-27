(ns binary-search-tree)

(defn value [node]
  (:value node))

(defn singleton [data]
  {:value data
   :left nil
   :right nil})

(defn insert [node data]
  (cond
    (nil? node) (singleton data)
    (< data (value node)) (assoc node :left (insert (:left node) data))
    (> data (value node)) (assoc node :right (insert (:right node) data))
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

(defn from-list [data]
  (reduce insert nil data))