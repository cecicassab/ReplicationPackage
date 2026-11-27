(ns pov)

(defn of [tree root]
  (let [children (fn [node]
                  (filter #(not= root %) (filter (fn [edge] (= node (first edge))) tree)))]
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
            (recur (first next-nodes) new-path new-visited)))))))

(defn path-from-to [tree node1 node2]
  (let [path1 (of tree node1)
        path2 (of tree node2)
        common-ancestor (first (drop-while #(not= % (first (drop-while #(not= % %2) path2))) path1))]
    (concat (take-while #(not= % common-ancestor) (reverse path1))
            (rest (take-while #(not= % common-ancestor) path2)))))