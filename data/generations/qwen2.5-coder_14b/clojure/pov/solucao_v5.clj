(ns pov)

(defn of [tree root]
  (let [children (fn [node]
                  (filter #(not= root %) (filter #(contains? (get tree %) node) (keys tree))))]
    (loop [current root
           path []
           visited #{}]
      (if (contains? visited current)
        (reverse path)
        (recur (first (children current))
               (conj path current)
               (conj visited current))))))

(defn path-from-to [tree node1 node2]
  (let [pov1 (of tree node1)
        pov2 (of tree node2)
        common-ancestor (first (filter (set pov1) pov2))]
    (concat (take-while #(not= % common-ancestor) (reverse pov1))
            [common-ancestor]
            (rest (take-while #(not= % common-ancestor) pov2)))))