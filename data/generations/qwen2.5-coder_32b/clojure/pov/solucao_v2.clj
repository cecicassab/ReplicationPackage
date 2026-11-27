(ns pov)

(defn of [tree root]
  (letfn [(reparent [node parent]
            (->> (tree node)
                 (remove #(= % parent))
                 (map #(vector % (reparent % node)))
                 (into {node parent})))]
    (reparent root nil)))

(defn path-from-to [tree from to]
  (letfn [(find-path [node target path]
            (if (= node target)
              (conj path node)
              (some #(find-path % target (conj path node))
                    (keys (tree node)))))]
    (let [reoriented (of tree from)]
      (loop [current to
             path []]
        (if (nil? current)
          path
          (recur (reoriented current) (conj path current)))))))