(ns zipper)

(defn from-tree [tree]
  {:tree tree :path []})

(defn value [{:keys [tree path]}]
  (get tree path))

(defn left [{:keys [tree path]}]
  (if (empty? path)
    nil
    (let [left-child (nth (get tree path) 0)]
      {:tree tree :path (conj path 0)})))

(defn right [{:keys [tree path]}]
  (if (empty? path)
    nil
    (let [right-child (nth (get tree path) 1)]
      {:tree tree :path (conj path 1)})))

(defn to-tree [{:keys [tree path]}]
  (reduce #(get %1 %2) tree path))

(defn up [{:keys [tree path]}]
  (if (empty? path)
    nil
    {:tree tree :path (butlast path)}))

(defn set-value [{:keys [tree path]} new-value]
  (let [updated-tree (assoc-in tree path new-value)]
    {:tree updated-tree :path path}))

(defn set-left [{:keys [tree path]} new-left-subtree]
  (let [updated-tree (assoc-in tree (conj path 0) new-left-subtree)]
    {:tree updated-tree :path path}))

(defn set-right [{:keys [tree path]} new-right-subtree]
  (let [updated-tree (assoc-in tree (conj path 1) new-right-subtree)]
    {:tree updated-tree :path path}))