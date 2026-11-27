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
  (loop [t tree p path]
    (if (seq p)
      (let [{:keys [dir value siblings]} (first p)
            rs (if (= dir :left) (cons t siblings) siblings)
            ls (if (= dir :right) (cons t siblings) (reverse siblings))
            new-tree (vector value (concat ls (reverse rs)))]
        (recur new-tree (rest p)))
      t)))

(defn up [{:keys [tree path]}]
  (when (seq path)
    (let [{:keys [dir value siblings]} (first path)
          rs (if (= dir :left) siblings (cons tree siblings))
          ls (if (= dir :right) siblings (reverse (cons tree siblings)))
          new-tree (vector value (concat ls (reverse rs)))]
      {:tree new-tree :path (rest path)})))

(defn set-value [{:keys [tree path]} new-value]
  {:tree (assoc tree 0 new-value) :path path})

(defn set-left [{:keys [tree path]} new-left]
  {:tree (assoc tree 1 (cons new-left (rest (second tree)))) :path path})

(defn set-right [{:keys [tree path]} new-right]
  {:tree (assoc tree 1 (concat (butlast (second tree)) [new-right])) :path path})