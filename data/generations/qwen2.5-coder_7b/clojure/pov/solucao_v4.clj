(ns pov)

(defn of [tree root]
  (letfn [(reparent [node parent]
            (if (= node root)
              {:value node :children []}
              (let [new-children (map #(reparent % node) (:children node))]
                {:value node :children new-children})))])]
    (reparent root nil)))

(defn path-from-to [tree from to]
  (letfn [(find-path [node target path]
            (cond
              (= node target) (reverse (conj path node))
              (seq (:children node)) (some #(find-path % target (conj path node)) (:children node))
              :else nil))]
    (find-path from to [])))