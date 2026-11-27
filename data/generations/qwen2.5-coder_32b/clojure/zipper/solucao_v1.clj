(ns zipper)

(defn from-tree [tree]
  {:tree tree :path '()})

(defn value [{:keys [tree]}]
  (first tree))

(defn left [{:keys [tree path]}]
  (let [[v [l & ls]] tree]
    (when l
      {:tree l :path (cons {:dir :left :value v :siblings ls} path)})))

(defn right [{:keys [tree path]}]
  (let [[v ls] tree
        [l & rs] (reverse ls)]
    (when l
      {:tree l :path (cons {:dir :right :value v :siblings (reverse rs)} path)})))

(defn to-tree [{:keys [tree path]}]
  (reduce (fn [subtree {:keys [dir value siblings]}]
            (case dir
              :left (cons value (cons subtree siblings))
              :right (cons value (concat siblings [subtree]))))
          tree
          path))

(defn up [{:keys [tree path]}]
  (when-let [{:keys [dir value siblings]} (first path)]
    (let [new-tree (case dir
                     :left (cons value (cons tree siblings))
                     :right (cons value (concat siblings [tree])))]
      {:tree new-tree :path (rest path)})))

(defn set-value [{:keys [tree path]} new-value]
  {:tree (cons new-value (rest tree)) :path path})

(defn set-left [{:keys [tree path]} new-left]
  {:tree (cons (first tree) (cons new-left (rest (rest tree)))) :path path})

(defn set-right [{:keys [tree path]} new-right]
  {:tree (cons (first tree) (concat (butlast (rest tree)) [new-right])) :path path})