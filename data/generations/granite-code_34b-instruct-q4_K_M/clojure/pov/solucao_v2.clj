(ns pov)

(defn of [tree node]
  (let [parent (get-parent tree node)]
    (if (nil? parent)
      tree
      (let [new-tree (dissoc tree node)]
        (assoc new-tree parent (assoc (get new-tree parent) node (get tree node)))))))

(defn path-from-to [tree from to]
  (let [from-node (get-node tree from)
        to-node (get-node tree to)]
    (if (nil? from-node)
      nil
      (if (nil? to-node)
        nil
        (let [path (get-path from-node to-node)]
          (if (nil? path)
            nil
            (cons from path)))))))

(defn get-parent [tree node]
  (let [keys (keys tree)]
    (if (empty? keys)
      nil
      (let [parent (first (filter #(contains? (get tree %) node) keys))]
        (if (nil? parent)
          nil
          parent)))))

(defn get-node [tree node]
  (let [keys (keys tree)]
    (if (empty? keys)
      nil
      (let [node-value (get tree node)]
        (if (nil? node-value)
          nil
          node-value)))))

(defn get-path [from-node to-node]
  (let [keys (keys from-node)]
    (if (empty? keys)
      nil
      (let [child (first (filter #(= (get from-node %) to-node) keys))]
        (if (nil? child)
          nil
          (cons child (get-path from-node (get from-node child))))))))