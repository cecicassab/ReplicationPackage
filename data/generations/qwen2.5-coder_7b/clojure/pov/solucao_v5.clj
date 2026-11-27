(ns pov)

(defn of [tree root]
  (letfn [(reparent [node parent]
            (if (= node root)
              {:value node :children []}
              {:value node :children (map (fn [child] (reparent child node)) (get tree node))}))]
    (reparent root nil)))

(defn path-from-to [tree root from to]
  (letfn [(find-path [node target path]
            (cond
              (= node target) (reverse (conj path node))
              (seq (get node :children)) (some #(find-path % target (conj path node)) (get node :children))
              :else nil))]
    (find-path root to [])))