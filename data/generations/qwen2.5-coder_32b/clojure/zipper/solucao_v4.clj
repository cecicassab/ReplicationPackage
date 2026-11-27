(ns zipper)

(defn from-tree [tree]
  {:tree tree :path '()})

(defn value [{:keys [tree]}]
  (first tree))

(defn left [{:keys [tree path]}]
  (let [[v [l & ls :as children]] tree]
    (when l
      {:tree l :path (cons {:dir :left :value v :children ls} path)})))

(defn right [{:keys [tree path]}]
  (let [[v children] tree
        [l & ls] (reverse children)]
    (when l
      {:tree l :path (cons {:dir :right :value v :children (reverse ls)} path)})))

(defn to-tree [{:keys [tree path]}]
  (reduce (fn [subtree {:keys [dir value children]}]
            (case dir
              :left (with-meta (vector value (cons subtree children)) (meta subtree))
              :right (with-meta (vector value (concat children [subtree])) (meta subtree))))
          tree
          path))

(defn up [{:keys [tree path]}]
  (when-let [{:keys [dir value children]} (first path)]
    (let [new-children (case dir
                         :left (cons tree children)
                         :right (concat children [tree]))]
      {:tree (vector value new-children) :path (rest path)})))

(defn set-value [{:keys [tree path]} new-value]
  {:tree (assoc tree 0 new-value) :path path})

(defn set-left [{:keys [tree path]} new-left]
  (let [[v children] tree]
    {:tree (vector v (cons new-left (rest children))) :path path}))

(defn set-right [{:keys [tree path]} new-right]
  (let [[v children] tree]
    {:tree (vector v (concat (butlast children) [new-right])) :path path}))