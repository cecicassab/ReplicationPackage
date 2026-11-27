(ns pov)

(defn of [tree root target]
  (letfn [(reparent [node parent]
            (reduce (fn [acc child]
                      (assoc acc child (reparent child node)))
                    {parent node}
                    (remove #(= % parent) (tree node))))]
    (reparent root nil)))

(defn path-from-to [tree root start end]
  (letfn [(find-path [node target path]
            (if (= node target)
              (conj path node)
              (some #(find-path % target (conj path node))
                    (tree node))))]
    (let [reoriented (of tree root start)]
      (loop [current end
             path []]
        (if (nil? current)
          nil
          (if (= current start)
            (conj path current)
            (recur (reoriented current) (conj path current))))))))