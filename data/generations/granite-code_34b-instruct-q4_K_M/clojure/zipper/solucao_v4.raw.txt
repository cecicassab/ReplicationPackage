(ns zipper)

(defn from-tree [t]
  {:tree t
   :focus t})

(defn value [z]
  (:focus z))

(defn left [z]
  (if (empty? (first (:focus z)))
    z
    (assoc z :focus (first (:focus z)))))

(defn right [z]
  (if (empty? (rest (:focus z)))
    z
    (assoc z :focus (rest (:focus z)))))

(defn to-tree [z]
  (:tree z))

(defn up [z]
  (if (empty? (:focus z))
    z
    (assoc z :focus (list (:focus z)))))

(defn set-value [z v]
  (assoc z :focus v))

(defn set-left [z v]
  (assoc z :focus (cons v (:focus z))))

(defn set-right [z v]
  (assoc z :focus (concat (:focus z) (list v)))