(ns list-ops)

(defn append 
  "Given two vectors, it adds all the items in the second vector to the
  end of the first vector."
  [coll1 coll2]
  (loop [remaining-coll2 coll2, result coll1]
    (if (empty? remaining-coll2)
      result
      (recur (rest remaining-coll2) (conj result (first remaining-coll2))))))

(defn concatenate 
  "Given a vector of vectors, it combines all the vectors into one flattened
  vector."
  [colls]
  (if (empty? colls)
    []
    (append (first colls) (concatenate (rest colls)))))

(defn select-if
  "Given a predicate and a vector, it returns the vector of all items for
  which predicate(item) is true."
  [pred coll]
  (loop [remaining coll, result []]
    (if (empty? remaining)
      result
      (let [current (first remaining)]
        (if (pred current)
          (recur (rest remaining) (conj result current))
          (recur (rest remaining) result))))))

(defn length 
  "Given a vector, it returns the number of items within it."
  [coll]
  (loop [remaining coll, count 0]
    (if (empty? remaining)
      count
      (recur (rest remaining) (inc count)))))

(defn apply-to-each 
  "Given a function and a vector, it returns the vector of the results of
  applying function(item) on all items."
  [f coll]
  (loop [remaining coll, result []]
    (if (empty? remaining)
      result
      (recur (rest remaining) (conj result (f (first remaining)))))))

(defn foldl 
  "Given a function, a vector, and initial accumulator, it folds (reduces)
  each item into the accumulator from the left."
  [f coll acc]
  (loop [remaining coll, current-acc acc]
    (if (empty? remaining)
      current-acc
      (recur (rest remaining) (f current-acc (first remaining))))))

(defn foldr
  "Given a function, a vector, and an initial accumulator, it folds (reduces)
  each item into the accumulator from the right."
  [f coll acc]
  (if (empty? coll)
    acc
    (f (first coll) (foldr f (rest coll) acc))))

(defn reverse-order 
  "Given a vector, it returns a vector with all the original items, but in
  reverse order."
  [coll]
  (loop [remaining coll, result []]
    (if (empty? remaining)
      (vec result)
      (recur (rest remaining) (cons (first remaining) result)))))