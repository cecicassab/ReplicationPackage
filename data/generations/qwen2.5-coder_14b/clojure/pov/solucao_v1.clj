(ns pov)

(defn of [tree root]
  (let [children (fn [node]
                  (filter #(not= root %) (filter (fn [edge] (or (= node (first edge)) (= node (second edge)))) tree)))]
    (loop [current root
           path []
           visited #{}]
      (if (contains? visited current)
        path
        (let [new-path (conj path current)
              new-visited (conj visited current)
              next-nodes (children current)]
          (if (empty? next-nodes)
            new-path
            (recur (first next-nodes) new-path new-visited)))))))

(defn path-from-to [tree from to]
  (let [pov-tree (of tree from)]
    (loop [current from
           path []]
      (if (= current to)
        (reverse path)
        (let [next-node (first (filter #(not= from %) (filter (fn [edge] (or (= current (first edge)) (= current (second edge)))) pov-tree)))]
          (recur next-node (conj path current)))))))