(ns zipper)

(defn from-tree [tree]
  {:tree tree :path []})

(defn to-tree [{:keys [tree]}]
  tree)

(defn value [{:keys [tree]}]
  (first tree))

(defn left [{:keys [tree path]}]
  (let [[v children] tree]
    (when (seq children)
      (from-tree [(first children) (rest children)])
      {:tree [(first children) (rest children)] :path (conj path [v children])})))

(defn right [{:keys [tree path]}]
  (let [[v children] tree]
    (when (seq children)
      (let [rest-children (rest children)]
        (when (seq rest-children)
          {:tree [(first rest-children) (rest rest-children)] :path (conj path [v children])})))))

(defn up [{:keys [path]}]
  (when (seq path)
    (let [[parent-tree children] (last path)]
      {:tree parent-tree :path (butlast path)})))

(defn set-value [{:keys [tree path]} new-value]
  {:tree [new-value (second tree)] :path path})

(defn set-left [{:keys [tree path]} new-left]
  {:tree [(first tree) (cons new-left (rest (second tree)))] :path path})

(defn set-right [{:keys [tree path]} new-right]
  {:tree [(first tree) (concat (butlast (second tree)) [new-right] (when (seq (rest (rest (second tree)))) (rest (rest (second tree)))))] :path path})

(defn insert-before [{:keys [tree path]} new-subtree]
  (let [[v children] tree]
    {:tree [(first tree) (concat (butlast children) [new-subtree] (when (seq children) [v] (rest children)))] :path path}))

(defn insert-after [{:keys [tree path]} new-subtree]
  (let [[v children] tree]
    {:tree [(first tree) (concat children [new-subtree])] :path path}))

(defn delete [{:keys [tree path]}]
  (let [[v children] tree]
    (if (seq path)
      (let [[parent-tree parent-children] (last path)]
        {:tree parent-tree :path (butlast path)})
      (when (seq children)
        {:tree [(first children) (rest children)]}))))