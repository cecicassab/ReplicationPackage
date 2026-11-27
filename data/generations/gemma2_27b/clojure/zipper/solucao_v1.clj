(ns zipper)

(defn from-tree [tree]
  {:tree tree :path []})

(defn value [{:keys [tree path]}]
  (get tree path))

(defn left [{:keys [tree path]}]
  (if (empty? path)
    nil
    (let [left-child (nth (tree path) 0)]
      {:tree tree :path (conj path 0)})))

(defn right [{:keys [tree path]}]
  (if (empty? path)
    nil
    (let [right-child (nth (tree path) 1)]
      {:tree tree :path (conj path 1)})))

(defn to-tree [{:keys [tree path]}]
  (reduce #(get %1 %2) tree path))

(defn up [{:keys [tree path]}]
  (if (empty? path)
    nil
    {:tree tree :path (butlast path)}))

(defn set-value [new-value {:keys [tree path]}]
  (assoc-in tree path new-value))

(defn set-left [new-left-subtree {:keys [tree path]}]
  (if (empty? path)
    tree
    (let [parent (assoc-in tree (butlast path) (nth (tree path) 0))]
      (assoc parent (last path) new-left-subtree))))

(defn set-right [new-right-subtree {:keys [tree path]}]
  (if (empty? path)
    tree
    (let [parent (assoc-in tree (butlast path) (nth (tree path) 1))]
      (assoc parent (last path) new-right-subtree))))