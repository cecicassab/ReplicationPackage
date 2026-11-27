(ns pov)

(defn of [tree node]
  (let [parent (get-in tree [node :parent])
        grandparent (get-in tree [parent :parent])
        children (get-in tree [node :children])
        siblings (get-in tree [parent :children])
        new-tree (update-in tree [node :parent] (constantly nil))
        new-tree (update-in new-tree [parent :children] (partial remove #{node}))
        new-tree (update-in new-tree [grandparent :children] (partial remove #{parent}))]
    (reduce (fn [t child] (assoc-in t [child :parent] node)) new-tree children)
    (assoc-in new-tree [node :parent] grandparent)
    (update-in new-tree [grandparent :children] (partial conj node))))

(defn path-from-to [tree start-node end-node]
  (loop [node end-node path [end-node]]
    (if (= node start-node)
      path
      (recur (get-in tree [node :parent]) (conj path (get-in tree [node :parent]))))))