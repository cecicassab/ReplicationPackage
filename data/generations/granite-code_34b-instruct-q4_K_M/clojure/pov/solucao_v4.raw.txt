(ns pov)

(defn of [tree node]
  (let [parent (get-parent tree node)]
    (if (nil? parent)
      tree
      (assoc tree node (assoc (get tree node) :children (cons parent (:children (get tree node))))))))

(defn path-from-to [tree from to]
  (let [from-node (get-node-and-path tree from)
        to-node (get-node-and-path tree to)]
    (if (or (nil? from-node) (nil? to-node))
      nil
      (get-path-from-to-nodes from-node to-node))))

(defn get-parent [tree node]
  (let [node-children (:children (get tree node))]
    (if (empty? node-children)
      nil
      (first node-children))))

(defn get-node-and-path [tree node]
  (let [node-children (:children (get tree node))]
    (if (empty? node-children)
      nil
      (let [child-node (first node-children)
            child-node-and-path (get-node-and-path tree child-node)]
        (if (nil? child-node-and-path)
          {:node node :path [node]}
          (assoc child-node-and-path :path (cons node (:path child-node-and-path))))))))

(defn get-path-from-to-nodes [from-node to-node]
  (let [from-node-path (:path from-node)
        to-node-path (:path to-node)]
    (if (some #(= % to-node-path) from-node-path)
      nil
      (let [common-path (first (filter #(= % to-node-path) from-node-path))]
        (if (nil? common-path)
          nil
          (let [from-node-index (get-index from-node-path common-path)
                to-node-index (get-index to-node-path common-path)]
            (if (> from-node-index to-node-index)
              (reverse (subvec from-node-path to-node-index))
              (subvec from-node-path from-node-index))))))))

(defn get-index [path node]
  (let [index (first (keep-indexed #(when (= %2 node) %1) path))]
    (if (nil? index)
      nil
      index)))