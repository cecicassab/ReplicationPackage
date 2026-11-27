(ns zipper)

(defn from-tree [t]
  {:tree t
   :focus t})

(defn value [{:keys [focus]}]
  (:value focus))

(defn left [{:keys [focus]}]
  (let [left (:left focus)]
    (when left
      {:tree (:tree focus)
       :focus left})))

(defn right [{:keys [focus]}]
  (let [right (:right focus)]
    (when right
      {:tree (:tree focus)
       :focus right})))

(defn to-tree [{:keys [tree]}]
  tree)

(defn up [{:keys [tree focus]}]
  (let [parent (:parent focus)]
    (when parent
      {:tree tree
       :focus parent})))

(defn set-value [z v]
  (assoc z :focus (assoc (:focus z) :value v)))

(defn set-left [z t]
  (assoc z :focus (assoc (:focus z) :left t)))

(defn set-right [z t]
  (assoc z :focus (assoc (:focus z) :right t)))