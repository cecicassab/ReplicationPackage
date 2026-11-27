(ns zipper)

(defrecord Loc [node path])

(defn from-tree [tree]
  (Loc. tree nil))

(defn to-tree [{:keys [node]}]
  node)

(defn value [{:keys [node]}]
  (:value node))

(defn left [{:keys [node path]}]
  (when-let [left-node (:left node)]
    (Loc. left-node (conj path {:node node :focus :left}))))

(defn right [{:keys [node path]}]
  (when-let [right-node (:right node)]
    (Loc. right-node (conj path {:node node :focus :right}))))

(defn up [{:keys [path]}]
  (when path
    (let [{:keys [node focus]} (peek path)]
      (Loc. node (pop path)))))

(defn set-value [{:keys [node path]} new-value]
  (Loc. (assoc node :value new-value) path))

(defn set-left [{:keys [node path]} new-left]
  (Loc. (assoc node :left new-left) path))

(defn set-right [{:keys [node path]} new-right]
  (Loc. (assoc node :right new-right) path))