(ns zipper)

(defn from-tree [t]
  {:tree t
   :focus t})

(defn value [z]
  (:focus z))

(defn left [z]
  (if (empty? (get-in z [:focus :left]))
    z
    (assoc z :focus (get-in z [:focus :left]))))

(defn right [z]
  (if (empty? (get-in z [:focus :right]))
    z
    (assoc z :focus (get-in z [:focus :right]))))

(defn to-tree [z]
  (:tree z))

(defn up [z]
  (if (empty? (get-in z [:focus :up]))
    z
    (assoc z :focus (get-in z [:focus :up]))))

(defn set-value [z v]
  (assoc z :focus (assoc (:focus z) :value v)))

(defn set-left [z v]
  (assoc z :focus (assoc (:focus z) :left v)))

(defn set-right [z v]
  (assoc z :focus (assoc (:focus z) :right v)))