(ns binary-search-tree)

(defn value [node]
  (if (nil? node)
    nil
    (:value node)))

(defn singleton [v]
  {:value v, :left nil, :right nil})

(defn insert [node value]
  (if (nil? node)
    (singleton value)
    (let [current-value (value node)]
      (if (<= value current-value)
        (assoc node :left (insert (left node) value))
        (assoc node :right (insert (right node) value))))))

(defn left [node]
  (if (nil? node)
    nil
    (:left node)))

(defn right [node]
  (if (nil? node)
    nil
    (:right node)))

(defn to-list [node]
  (if (nil? node)
    []
    (concat (to-list (left node)) [(value node)] (to-list (right node)))))

(defn from-list [lst]
  (reduce insert nil lst))