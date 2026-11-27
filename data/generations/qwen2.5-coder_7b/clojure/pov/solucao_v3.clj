(ns pov)

(defn of [tree node]
  (letfn [(reparent [tree node parent]
            (if (= node (first tree))
              (cons node (map (fn [child] (reparent child node node)) (rest tree)))
              (cons (first tree) (map (fn [child] (if (= child node)
                                                  (reparent child node parent)
                                                  child)) (rest tree))))]
    (reparent tree node nil)))

(defn path-from-to [tree from to]
  (letfn [(find-path [tree node path]
            (cond
              (= node from) (reverse (conj path node))
              (seq (rest tree)) (some #(find-path % node (conj path (first tree))) (rest tree))
              :else nil))]
    (find-path tree to [])))