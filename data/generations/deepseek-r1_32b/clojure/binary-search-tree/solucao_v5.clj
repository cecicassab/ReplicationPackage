(ns binary-search-tree)

(defn value [node]
  (:value node))

(defn singleton [val]
  {:value val, :left nil, :right nil})

(defn insert [tree val]
  (if (nil? tree)
    (singleton val)
    (let [current-val (value tree)]
      (if (<= val current-val)
        (assoc tree :left (insert (left tree) val))
        (assoc tree :right (insert (right tree) val))))))

(defn left [node]
  (:left node))

(defn right [node]
  (:right node))

(defn to-list [tree]
  (if (nil? tree)
    []
    (concat (to-list (left tree)) [(value tree)] (to-list (right tree)))))

(defn from-list [lst]
  (reduce insert nil lst))