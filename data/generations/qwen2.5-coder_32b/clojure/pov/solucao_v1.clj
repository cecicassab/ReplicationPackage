(ns pov)

(defn of [tree root]
  (letfn [(reparent [node parent]
            (reduce-kv (fn [acc k v]
                         (assoc acc k (reparent k node)))
                       (dissoc tree node parent)
                       (get tree node)))]
    (reparent root nil)))

(defn path-from-to [tree from to]
  (letfn [(find-path [node target path]
            (if (= node target)
              path
              (some #(find-path % target (conj path node))
                    (keys (get tree node)))))]
    (let [path-from-root (find-path root from [])
          path-to-root (find-path root to [])
          common-prefix (take-while (partial =) (reverse path-from-root) (reverse path-to-root))
          path-from-common (drop (count common-prefix) path-from-root)
          path-to-common (drop (count common-prefix) path-to-root)]
      (concat (reverse path-from-common) path-to-common))))