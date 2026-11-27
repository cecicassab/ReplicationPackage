(ns binary-search-tree)

(defn value [node]
  (get node :value))

(defn singleton [v]
  {:value v :left nil :right nil})

(defn insert [node v]
  (cond
    (nil? node) (singleton v)
    (< v (value node)) (assoc node :left (insert (left node) v))
    (>= v (value node)) (assoc node :right (insert (right node) v))))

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