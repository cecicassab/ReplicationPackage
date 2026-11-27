(ns zipper)

(defn from-tree [tree]
  {:focus tree :path '()})

(defn value [{:keys [focus]}]
  (first focus))

(defn left [{:keys [focus path]}]
  (let [[v l r] focus]
    (if (seq l)
      {:focus (first l) :path (cons {:dir :left :value v :right r} path)}
      nil)))

(defn right [{:keys [focus path]}]
  (let [[v l r] focus]
    (if (seq r)
      {:focus (first r) :path (cons {:dir :right :value v :left l} path)}
      nil)))

(defn to-tree [{:keys [focus path]}]
  (loop [f focus p path]
    (if (seq p)
      (let [{:keys [dir value left right]} (first p)]
        (recur (case dir
                 :left (with-meta (vector value (cons f left) right) (meta f))
                 :right (with-meta (vector value left (cons f right)) (meta f)))
               (rest p)))
      f)))

(defn up [{:keys [focus path]}]
  (when (seq path)
    (let [{:keys [dir value left right]} (first path)]
      {:focus (vector value (if (= dir :left) (rest left) left)
                           (if (= dir :right) (rest right) right))
       :path (rest path)})))

(defn set-value [{:keys [focus path]} new-value]
  {:focus (assoc focus 0 new-value) :path path})

(defn set-left [{:keys [focus path]} new-left]
  {:focus (assoc focus 1 new-left) :path path})

(defn set-right [{:keys [focus path]} new-right]
  {:focus (assoc focus 2 new-right) :path path})