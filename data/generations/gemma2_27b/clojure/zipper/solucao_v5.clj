(ns zipper)

(defn from-tree [tree]
  {:tree tree :path []})

(defn value [{:keys [tree path]}]
  (if (empty? path)
    (first tree)
    (recur (last path) (butlast path))))

(defn left [{:keys [tree path]}]
  (if (empty? path)
    (if (seq (rest tree))
      {:tree (rest tree) :path [tree]}
      nil)
    (recur (last path) (butlast path))))

(defn right [{:keys [tree path]}]
  (if (empty? path)
    (if (seq (rest tree))
      {:tree (rest tree) :path [tree]}
      nil)
    (recur (last path) (butlast path))))

(defn to-tree [{:keys [tree path]}]
  (if (empty? path)
    tree
    (recur (last path) (butlast path))))

(defn up [{:keys [tree path]}]
  (if (empty? path)
    nil
    {:tree (last path) :path (butlast path)}))

(defn set-value [new-value {:keys [tree path]}]
  (if (empty? path)
    {:tree [new-value] :path []}
    (assoc (update-in (from-tree tree) [:tree] #(set! (nth % (dec (count path))) new-value)) :path path)))

(defn set-left [new-tree {:keys [tree path]}]
  (if (empty? path)
    {:tree [new-tree] :path []}
    (assoc (update-in (from-tree tree) [:tree] #(assoc % (dec (count path)) new-tree)) :path path)))

(defn set-right [new-tree {:keys [tree path]}]
  (if (empty? path)
    {:tree [new-tree] :path []}
    (assoc (update-in (from-tree tree) [:tree] #(assoc % (dec (count path)) new-tree)) :path path)))