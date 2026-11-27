(ns pov)

(defn of [tree root]
  (let [children (fn [node]
                  (filter (fn [[k _]] (= node k)) tree))]
    (loop [current root
           path []
           visited #{}]
      (if (contains? visited current)
        (reverse path)
        (let [new-path (conj path current)
              new-visited (conj visited current)
              next-nodes (children current)]
          (if (empty? next-nodes)
            (reverse new-path)
            (recur (first (map second next-nodes)) new-path new-visited)))))))

(defn path-from-to [tree from to]
  (let [pov-tree (of tree from)]
    (loop [current from
           path []]
      (if (= current to)
        (reverse path)
        (let [next-node (first (filter (fn [[k _]] (= current k)) pov-tree))]
          (recur (second next-node) (conj path current)))))))