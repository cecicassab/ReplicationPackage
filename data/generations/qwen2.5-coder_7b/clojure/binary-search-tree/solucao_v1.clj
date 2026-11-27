(ns binary-search-tree)

(defn value [node]
  (get node :value))

(defn singleton [value]
  {:value value :left nil :right nil})

(defn insert [node value]
  (cond
    (nil? node) (singleton value)
    (< value (value node)) (assoc node :left (insert (left node) value))
    (>= value (value node)) (assoc node :right (insert (right node) value))))

(defn left [node]
  (get node :left))

(defn right [node]
  (get node :right))

(defn to-list [node]
  (cond
    (nil? node) []
    :else (concat (to-list (left node)) [(value node)] (to-list (right node)))))

(defn from-list [lst]
  (reduce insert nil lst))