(ns pov)

(defn of [tree root]
  (letfn [(reparent [node parent]
            (reduce (fn [acc child]
                      (assoc acc child (reparent child node)))
                    {parent node}
                    (remove #(= % parent) (tree node))))]
    (reparent root nil)))

(defn path-from-to [tree from to]
  (letfn [(find-path [node target path]
            (if (= node target)
              (conj path node)
              (some #(find-path % target (conj path node))
                    (remove #(contains? path %) (tree node)))))]
    (let [reoriented (of tree from)]
      (find-path from to []))))