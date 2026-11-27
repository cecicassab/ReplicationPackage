(ns zipper)

(defrecord Zipper [tree focus])

(defn from-tree [tree]
  (Zipper. tree nil))

(defn to-tree [{:keys [tree]}]
  tree)

(defn value [{:keys [focus]}]
  (if focus
    (:value focus)
    nil))

(defn left [{:keys [tree focus]}]
  (if focus
    (let [children (:children focus)]
      (if-let [prev (first children)]
        (Zipper. tree {:value prev :children (rest children)})))
    (Zipper. tree nil)))

(defn right [{:keys [tree focus]}]
  (if focus
    (let [children (:children focus)]
      (if-let [next (second children)]
        (Zipper. tree {:value next :children (drop 2 children)})))
    (Zipper. tree nil)))

(defn up [{:keys [tree focus]}]
  (if focus
    (let [parent (first (filter #(= (:children %) (list focus)) tree))]
      (if parent
        (Zipper. tree parent)
        (Zipper. tree nil)))
    (Zipper. tree nil)))

(defn set-value [{:keys [tree focus]} new-value]
  (if focus
    (Zipper. tree {:value new-value :children (:children focus)})
    (Zipper. tree nil)))

(defn set-left [{:keys [tree focus]} new-left]
  (if focus
    (Zipper. tree {:value (:value focus) :children (cons new-left (rest (:children focus)))})
    (Zipper. tree nil)))

(defn set-right [{:keys [tree focus]} new-right]
  (if focus
    (Zipper. tree {:value (:value focus) :children (cons (first (:children focus)) (cons new-right (drop 2 (:children focus)))))})
    (Zipper. tree nil)))

(defn insert-before [{:keys [tree focus]} new-tree]
  (if focus
    (Zipper. tree {:value (:value focus) :children (cons new-tree (cons focus (rest (:children focus))))})
    (Zipper. tree nil)))

(defn insert-after [{:keys [tree focus]} new-tree]
  (if focus
    (Zipper. tree {:value (:value focus) :children (cons (first (:children focus)) (cons focus (cons new-tree (drop 2 (:children focus))))})})
    (Zipper. tree nil)))

(defn delete [{:keys [tree focus]}]
  (if focus
    (let [parent (first (filter #(= (:children %) (list focus)) tree))]
      (if parent
        (let [new-children (remove #(= % focus) (:children parent))]
          (if (seq new-children)
            (Zipper. tree parent)
            (Zipper. tree (first (filter #(seq (:children %)) (rest tree)))))
          )
        (Zipper. tree nil)
      ))
    (Zipper. tree nil)))