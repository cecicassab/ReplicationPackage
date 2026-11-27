(ns zipper)

(defn from-tree [t]
  {:tree t
   :focus t})

(defn value [z]
  (:focus z))

(defn left [z]
  (if (empty? (value z))
    z
    (assoc z :focus (first (value z)))))

(defn right [z]
  (if (empty? (value z))
    z
    (assoc z :focus (last (value z)))))

(defn to-tree [z]
  (:tree z))

(defn up [z]
  (if (empty? (value z))
    z
    (assoc z :focus (value (first (value z))))))

(defn set-value [z v]
  (assoc z :focus v))

(defn set-left [z v]
  (assoc z :tree (assoc-in (:tree z) [0] v)))

(defn set-right [z v]
  (assoc z :tree (assoc-in (:tree z) [1] v)))