(ns zipper)

(defrecord Loc [node path])

(defn from-tree [tree]
  (Loc. tree nil))

(defn to-tree [{:keys [node]}]
  node)

(defn value [{:keys [node]}]
  (:value node))

(defn left [{:keys [node path]}]
  (when-let [left (:left node)]
    (Loc. left (conj path {:node node :focus :left}))))

(defn right [{:keys [node path]}]
  (when-let [right (:right node)]
    (Loc. right (conj path {:node node :focus :right}))))

(defn up [{:keys [path]}]
  (when path
    (let [{:keys [node focus]} (peek path)]
      (Loc. node (pop path)))))

(defn set-value [loc v]
  (let [{:keys [node path]} loc]
    (Loc. (assoc node :value v) path)))

(defn set-left [loc subtree]
  (let [{:keys [node path]} loc]
    (Loc. (assoc node :left subtree) path)))

(defn set-right [loc subtree]
  (let [{:keys [node path]} loc]
    (Loc. (assoc node :right subtree) path)))

(defn insert-before [{:keys [node path]} subtree]
  (let [{:keys [node focus]} (peek path)]
    (Loc. node (conj path {:node (assoc node (if (= focus :left) :left :right) subtree) :focus focus}))))

(defn insert-after [{:keys [node path]} subtree]
  (let [{:keys [node focus]} (peek path)]
    (Loc. node (conj path {:node (assoc node (if (= focus :right) :right :left) subtree) :focus focus}))))

(defn delete [{:keys [node path]}]
  (let [{:keys [node focus]} (peek path)]
    (if (empty? path)
      (Loc. nil nil)
      (let [parent (peek (pop path))]
        (Loc. (assoc parent (if (= focus :left) :left :right) nil) (pop path))))))