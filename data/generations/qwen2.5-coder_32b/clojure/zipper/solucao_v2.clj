(ns zipper)

(defn from-tree [tree]
  {:tree tree :path '()})

(defn value [{:keys [tree]}]
  (first tree))

(defn left [{:keys [tree path]}]
  (let [[v [l & ls :as children]] tree]
    (when l
      {:tree l :path (cons {:dir :left :value v :children children} path)})))

(defn right [{:keys [tree path]}]
  (let [[v children] tree
        [l & ls] children]
    (when ls
      {:tree (first ls) :path (cons {:dir :right :value v :children children} path)})))

(defn to-tree [{:keys [tree path]}]
  (reduce (fn [t {:keys [dir value children]}]
            (case dir
              :left (with-meta (assoc children 0 t) (meta children))
              :right (with-meta (assoc children (inc (.indexOf children (first children))) t) (meta children))))
          tree
          (reverse path)))

(defn up [{:keys [tree path]}]
  (when-let [{:keys [dir value children]} (first path)]
    (let [new-children (case dir
                         :left (assoc children 0 tree)
                         :right (assoc children (inc (.indexOf children (first children))) tree))]
      {:tree (with-meta (vec (cons value new-children)) (meta children))
       :path (rest path)})))

(defn set-value [{:keys [tree path]} new-value]
  {:tree (with-meta (assoc tree 0 new-value) (meta tree))
   :path path})

(defn set-left [{:keys [tree path]} new-left]
  (let [[v children] tree]
    {:tree (with-meta (assoc children 0 new-left) (meta children))
     :path path}))

(defn set-right [{:keys [tree path]} new-right]
  (let [[v children] tree]
    {:tree (with-meta (assoc children 1 new-right) (meta children))
     :path path}))