(ns zipper)

(defn from-tree [tree]
  {:tree tree, :path []})

(defn to-tree [{:keys [tree]}]
  tree)

(defn value [{:keys [tree]}]
  (if tree
    (first tree)
    nil))

(defn left [{:keys [tree path]}]
  (if tree
    (let [children (second tree)]
      (if (seq children)
        (let [new-path (conj path {:node tree, :index 0})]
          {:tree (first children), :path new-path})
        {:tree nil, :path path}))
    {:tree nil, :path path}))

(defn right [{:keys [tree path]}]
  (if tree
    (let [children (second tree)]
      (if (seq children)
        (let [index (get-in path [:index])]
          (if (< index (dec (count children)))
            (let [new-path (conj path {:node tree, :index (inc index)})]
              {:tree (nth children (inc index)), :path new-path})
            {:tree nil, :path path}))
        {:tree nil, :path path}))
    {:tree nil, :path path}))

(defn up [{:keys [path]}]
  (if (seq path)
    (let [{:keys [node index]} (last path)]
      (let [parent (first node)
            children (second node)]
        (if (seq children)
          (let [new-path (butlast path)]
            {:tree (nth children index), :path new-path})
          {:tree nil, :path path})))
    {:tree nil, :path path}))

(defn set-value [{:keys [path]} new-value]
  (if (seq path)
    (let [{:keys [node index]} (last path)]
      (let [new-node (assoc node 0 new-value)]
        (let [parent (first node)
              children (second node)]
          (if (seq children)
            (let [new-path (butlast path)]
              {:tree (assoc children index new-node), :path new-path})
            {:tree nil, :path path}))))
    {:tree nil, :path path}))

(defn set-left [{:keys [path]} new-left]
  (if (seq path)
    (let [{:keys [node index]} (last path)]
      (let [new-node (assoc node 1 (cons new-left (second node)))]
        (let [parent (first node)
              children (second node)]
          (if (seq children)
            (let [new-path (butlast path)]
              {:tree (assoc children index new-node), :path new-path})
            {:tree nil, :path path}))))
    {:tree nil, :path path}))

(defn set-right [{:keys [path]} new-right]
  (if (seq path)
    (let [{:keys [node index]} (last path)]
      (let [new-node (assoc node 1 (conj (second node) new-right))]
        (let [parent (first node)
              children (second node)]
          (if (seq children)
            (let [new-path (butlast path)]
              {:tree (assoc children index new-node), :path new-path})
            {:tree nil, :path path}))))
    {:tree nil, :path path}))