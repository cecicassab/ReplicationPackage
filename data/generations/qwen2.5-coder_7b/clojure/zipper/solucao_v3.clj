(ns zipper)

(defn from-tree [tree]
  {:tree tree
   :path []
   :focus tree})

(defn to-tree [{:keys [tree]}]
  tree)

(defn value [{:keys [focus]}]
  focus)

(defn prev [{:keys [tree path focus]}]
  (if-let [parent (first path)]
    (let [index (.indexOf (:children parent) focus)]
      (if (> index 0)
        (assoc-in {:tree tree
                   :path (rest path)
                   :focus (nth (:children parent) (dec index))}
                  (conj (vec (butlast path)) :children index)
                  (nth (:children parent) (dec index)))
        (assoc-in {:tree tree
                   :path (rest path)
                   :focus parent}
                  (conj (vec (butlast path)) :children index)
                  parent)))
    nil))

(defn next [{:keys [tree path focus]}]
  (if-let [parent (first path)]
    (let [index (.indexOf (:children parent) focus)]
      (if (< index (dec (count (:children parent))))
        (assoc-in {:tree tree
                   :path (rest path)
                   :focus (nth (:children parent) (inc index))}
                  (conj (vec (butlast path)) :children index)
                  (nth (:children parent) (inc index)))
        (assoc-in {:tree tree
                   :path (rest path)
                   :focus parent}
                  (conj (vec (butlast path)) :children index)
                  parent)))
    nil))

(defn up [{:keys [tree path focus]}]
  (if-let [parent (first path)]
    (assoc-in {:tree tree
               :path (rest path)
               :focus parent}
              (conj (vec (butlast path)) :children (.indexOf (:children parent) focus))
              parent)
    nil))

(defn set-value [{:keys [tree path focus]} new-value]
  (assoc-in {:tree (assoc-in tree (conj (vec (butlast path)) :children (.indexOf (:children (first path)) focus)) new-value)
             :path path
             :focus new-value}))

(defn set-left [{:keys [tree path focus]} new-left]
  (assoc-in {:tree (assoc-in tree (conj (vec (butlast path)) :children (.indexOf (:children (first path)) focus) :left) new-left)
             :path path
             :focus (assoc focus :left new-left)}))

(defn set-right [{:keys [tree path focus]} new-right]
  (assoc-in {:tree (assoc-in tree (conj (vec (butlast path)) :children (.indexOf (:children (first path)) focus) :right) new-right)
             :path path
             :focus (assoc focus :right new-right)}))