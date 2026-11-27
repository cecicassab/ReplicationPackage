(ns zipper)

(defn from-tree [tree]
  {:node tree, :path []})

(defn value [zipper]
  (if-let [node (:node zipper)]
    (:value node)
    nil))

(defn left [zipper]
  (let [current-node (:node zipper)]
    (if (nil? current-node)
      nil
      (let [left-child (:left current-node)]
        {:node left-child, :path (conj (:path zipper) {:parent current-node, :side :left, :other (:right current-node)})}))))

(defn right [zipper]
  (let [current-node (:node zipper)]
    (if (nil? current-node)
      nil
      (let [right-child (:right current-node)]
        {:node right-child, :path (conj (:path zipper) {:parent current-node, :side :right, :other (:left current-node)})}))))

(defn to-tree [zipper]
  (loop [current-node (:node zipper)
         path (:path zipper)]
    (if (empty? path)
      current-node
      (let [context (last path)]
        (let [parent (:parent context)
              side (:side context)
              other (:other context)
              new-parent (assoc parent side current-node)]
          (recur new-parent (pop path)))))))

(defn up [zipper]
  (if (empty? (:path zipper))
    nil
    (let [context (last (:path zipper))]
      (let [parent (:parent context)
            side (:side context)
            other (:other context)
            new-parent (assoc parent side (:node zipper))]
        {:node new-parent, :path (pop (:path zipper))}))))

(defn set-value [zipper new-value]
  (let [current-node (:node zipper)]
    (if (nil? current-node)
      zipper
      {:node (assoc current-node :value new-value), :path (:path zipper)})))

(defn set-left [zipper new-left]
  (let [current-node (:node zipper)]
    (if (nil? current-node)
      zipper
      {:node (assoc current-node :left new-left), :path (:path zipper)})))

(defn set-right [zipper new-right]
  (let [current-node (:node zipper)]
    (if (nil? current-node)
      zipper
      {:node (assoc current-node :right new-right), :path (:path zipper)})))