(ns pov)

(defn of [tree node]
  (let [children (filter #(not= node (first %)) tree)
        parent (first (filter #(some #{node} (rest %)) tree))]
    (if parent
      (let [parent-children (rest parent)
            new-tree (remove #(= parent %) tree)
            new-tree (conj new-tree (cons node (remove #{node} parent-children)))
            new-tree (map #(if (some #{(first %)} parent-children)
                            (cons (first %) (remove #{node} (rest %)))
                            %)
                          new-tree)]
        (of new-tree node))
      tree)))

(defn path-from-to [tree from to]
  (let [pov-tree (of tree from)]
    (loop [current from
           path [from]]
      (if (= current to)
        path
        (let [next-node (first (filter #(some #{current} (rest %)) pov-tree))]
          (recur (first (rest next-node)) (conj path (first (rest next-node)))))))))