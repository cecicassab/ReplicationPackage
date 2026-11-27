(ns pov)

(defn of [tree node]
  (let [parent (get-parent tree node)]
    (if (nil? parent)
      tree
      (assoc tree node (assoc (get tree node) :parent parent)))))

(defn path-from-to [tree from to]
  (loop [node to
         path [to]]
    (if (= node from)
      path
      (recur (get-parent tree node) (conj path (get-parent tree node))))))