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
  (let [result (atom [])]
    (do
      (swap! result conj (value node))
      (when (not (nil? (left node)))
        (doseq [x (to-list (left node))]
          (swap! result conj x)))
      (when (not (nil? (right node)))
        (doseq [x (to-list (right node))]
          (swap! result conj x))))
    @result))

(defn from-list [data]
  (reduce insert nil data))