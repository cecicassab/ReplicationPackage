(ns pov)

(defn of [tree node]
  (let [parent (first (filter #(contains? % node) tree))]
    (if parent
      (recur (assoc tree node parent) parent)
      (assoc tree node nil))))

(defn path-from-to [tree start end]
  (loop [current start path []]
    (if (= current end)
      path
      (let [next (first (filter #(contains? % current) tree))]
        (recur next (conj path current))))))