### User:
(ns pov)

(defn of [tree node]
  (let [parent (get-in tree [node :parent])
        grandparent (get-in tree [parent :parent])
        children (get-in tree [node :children])
        siblings (get-in tree [parent :children])
        new-tree (update-in tree [node :parent] (constantly nil))
        new-tree (update-in new-tree [parent :children] (partial remove #{node}))
        new-tree (update-in new-tree [grandparent :children] (partial remove #{parent}))]
    (reduce (fn [t child] (update-in t [child :parent] (constantly node))) new-tree children)))

(defn path-from-to [tree from to]
  (loop [node to
         path [to]]
    (if (= node from)
      path
      (recur (get-in tree [node :parent]) (conj path (get-in tree [node :parent]))))))