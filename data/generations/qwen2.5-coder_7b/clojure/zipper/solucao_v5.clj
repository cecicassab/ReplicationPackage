(ns zipper)

(defrecord Zipper [tree path])

(defn from-tree [tree]
  (->Zipper tree []))

(defn to-tree [{:keys [tree]}]
  tree)

(defn value [{:keys [tree]}]
  (first tree))

(defn left [{:keys [tree path]}]
  (if-let [children (second tree)]
    (->Zipper (first children) (conj path [0]))
    nil))

(defn right [{:keys [tree path]}]
  (if-let [children (second tree)]
    (if-let [next-child (next children)]
      (->Zipper (first next-child) (conj path [1]))
      nil)
    nil))

(defn up [{:keys [tree path]}]
  (if (empty? path)
    nil
    (let [[parent-path child-path] (split-at (dec (count path)) path)]
      (->Zipper (nth parent-path (last child-path)) parent-path))))

(defn set-value [{:keys [path] :as zipper} new-value]
  (let [new-tree (assoc-in (to-tree zipper) path [new-value])]
    (->Zipper new-tree path)))

(defn set-left [{:keys [path] :as zipper} new-left]
  (let [new-tree (assoc-in (to-tree zipper) path [new-left (second (to-tree zipper))])]
    (->Zipper new-tree path)))

(defn set-right [{:keys [path] :as zipper} new-right]
  (let [new-tree (assoc-in (to-tree zipper) path [(first (to-tree zipper)) new-right])]
    (->Zipper new-tree path)))

(defn insert-before [{:keys [path] :as zipper} new-tree]
  (let [new-tree (assoc-in (to-tree zipper) path [new-tree (second (to-tree zipper))])]
    (->Zipper new-tree path)))

(defn insert-after [{:keys [path] :as zipper} new-tree]
  (let [new-tree (assoc-in (to-tree zipper) path [(first (to-tree zipper)) new-tree])]
    (->Zipper new-tree path)))

(defn delete [{:keys [path] :as zipper}]
  (if-let [parent-path (butlast path)]
    (let [new-tree (assoc-in (to-tree zipper) parent-path (remove (fn [child] (= child (to-tree zipper))) (nth parent-path (last path))))]
      (->Zipper new-tree parent-path))
    nil))