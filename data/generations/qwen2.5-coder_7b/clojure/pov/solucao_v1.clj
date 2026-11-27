(ns pov)

(defn of [tree root]
  (letfn [(reparent [node parent]
            (if (= node root)
              {:value node :children []}
              (let [children (filter #(not= (:value %) node) (:children parent))]
                {:value node :children (map #(reparent (:value %) %) children)})))]
    (reparent root tree)))

(defn path-from-to [tree from to]
  (letfn [(find-path [node target path]
            (if (= (:value node) target)
              (reverse (conj path node))
              (some #(find-path % target (conj path node)) (:children node))))]
    (find-path tree from to)))