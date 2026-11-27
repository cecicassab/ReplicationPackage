(ns zipper)

(defn from-tree [t]
  {:tree t
   :focus t})

(defn value [z]
  (:focus z))

(defn left [z]
  (if (empty? (:left (:focus z)))
    z
    (assoc z :focus (last (:left (:focus z))))))

(defn right [z]
  (if (empty? (:right (:focus z)))
    z
    (assoc z :focus (first (:right (:focus z))))))

(defn to-tree [z]
  (:tree z))

(defn up [z]
  (if (empty? (:up (:focus z)))
    z
    (assoc z :focus (:up (:focus z)))))

(defn set-value [z v]
  (assoc z :focus (assoc (:focus z) :data v)))

(defn set-left [z v]
  (assoc z :focus (assoc (:focus z) :left v)))

(defn set-right [z v]
  (assoc z :focus (assoc (:focus z) :right v)))