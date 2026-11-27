(ns pov)

(defn of [tree node]
  (let [parent (first (filter #(= node (second %)) tree))]
    (if parent
      (conj (of (remove #(= parent %) tree) (first parent)) node)
      [node])))

(defn path-from-to [tree start end]
  (loop [current start path []]
    (if (= current end)
      path
      (let [children (filter #(= current (first %)) tree)
            next (first (filter #(= end (second %)) children))]
        (recur (second next) (conj path (second next)))))))