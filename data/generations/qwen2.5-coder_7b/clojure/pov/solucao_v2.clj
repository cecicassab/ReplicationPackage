(ns pov)

(defn of [tree root]
  (letfn [(reparent [node parent]
            (assoc node :parent parent
                      :children (map #(reparent % node) (:children node))))]
    (reparent root nil)))

(defn path-from-to [tree from to]
  (letfn [(find-path [node target path]
            (cond
              (= node target) (reverse (conj path node))
              (seq (:children node)) (some #(find-path % target (conj path node)) (:children node))
              :else nil))]
    (find-path from to [])))