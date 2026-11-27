(ns zipper)

(defn from-tree [tree]
  {:focus tree, :path []})

(defn value [zipper]
  (:value (:focus zipper)))

(defn left [zipper]
  (let [current (:focus zipper)]
    (if-let [left-child (:left current)]
      {:focus left-child, :path (conj (:path zipper) {:parent-value (:value current), :parent-left (:left current), :parent-right (:right current), :side :left})}
      nil)))

(defn right [zipper]
  (let [current (:focus zipper)]
    (if-let [right-child (:right current)]
      {:focus right-child, :path (conj (:path zipper) {:parent-value (:value current), :parent-left (:left current), :parent-right (:right current), :side :right})}
      nil)))

(defn to-tree [zipper]
  (let [focus (:focus zipper)
        path (:path zipper)]
    (reduce (fn [current context]
              (let [parent-value (:parent-value context)
                    parent-left (:parent-left context)
                    parent-right (:parent-right context)
                    side (:side context)]
                (condp = side
                  :left {:value parent-value, :left current, :right parent-right}
                  :right {:value parent-value, :left parent-left, :right current})))
            focus
            (reverse path))))

(defn up [zipper]
  (if (empty? (:path zipper))
    nil
    (let [current (:focus zipper)
          path (:path zipper)
          context (last path)
          new-path (pop path)]
      (let [parent-value (:parent-value context)
            parent-left (:parent-left context)
            parent-right (:parent-right context)
            side (:side context)]
        (let [new-parent (condp = side
                           :left {:value parent-value, :left current, :right parent-right}
                           :right {:value parent-value, :left parent-left, :right current})]
          {:focus new-parent, :path new-path})))))

(defn set-value [zipper new-value]
  (let [current (:focus zipper)]
    {:focus (assoc current :value new-value), :path (:path zipper)}))

(defn set-left [zipper new-left]
  (let [current (:focus zipper)]
    {:focus (assoc current :left new-left), :path (:path zipper)}))

(defn set-right [zipper new-right]
  (let [current (:focus zipper)]
    {:focus (assoc current :right new-right), :path (:path zipper)}))