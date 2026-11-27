(ns zipper)

(defrecord Loc [node path])

(defn from-tree [tree]
  (Loc. tree nil))

(defn to-tree [{:keys [node path]}]
  (if (nil? path)
    node
    (to-tree (last path))))

(defn value [{:keys [node]}]
  (:value node))

(defn left [{:keys [node path]}]
  (let [left-node (first (:left node))]
    (when left-node
      (Loc. left-node (conj path (assoc node :left (rest (:left node))))))))

(defn right [{:keys [node path]}]
  (let [right-node (first (:right node))]
    (when right-node
      (Loc. right-node (conj path (assoc node :right (rest (:right node))))))))

(defn up [{:keys [path]}]
  (when path
    (let [[parent & rest-path] path]
      (Loc. parent rest-path))))

(defn set-value [{:keys [node path]} new-value]
  (Loc. (assoc node :value new-value) path))

(defn set-left [{:keys [node path]} new-left]
  (Loc. (assoc node :left new-left) path))

(defn set-right [{:keys [node path]} new-right]
  (Loc. (assoc node :right new-right) path))