(ns pov)

(defn of [tree node]
  (let [parent (first (filter #(= node (second %)) tree))]
    (if parent
      (recur (assoc tree (second parent) node) (first parent))
      (assoc tree node nil))))

(defn path-from-to [tree start finish]
  (loop [current start path []]
    (if (= current finish)
      path
      (let [next (first (filter #(= current (second %)) tree))]
        (recur (first next) (conj path current))))))