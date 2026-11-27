(ns list-ops)

(defn append 
  "Given two vectors, it adds all the items in the second vector to the
  end of the first vector."
  [coll1 coll2]
  (loop [result coll1, rest coll2]
    (if (empty? rest)
      result
      (recur (conj result (first rest)) (rest rest)))))

(defn concatenate 
  "Given a vector of vectors, it combines all the vectors into one flattened
  vector."
  [colls]
  (loop [result [], rest colls]
    (if (empty? rest)
      result
      (recur (append result (first rest)) (rest rest)))))

(defn select-if
  "Given a predicate and a vector, it returns the vector of all items for
  which predicate(item) is true."
  [pred coll]
  (loop [result [], rest coll]
    (if (empty? rest)
      result
      (let [current (first rest)]
        (if (pred current)
          (recur (conj result current) (rest rest))
          (recur result (rest rest)))))))

(defn length 
  "Given a vector, it returns the number of items within it."
  [coll]
  (loop [count 0, rest coll]
    (if (empty? rest)
      count
      (recur (inc count) (rest rest)))))

(defn apply-to-each 
  "Given a function and a vector, it returns the vector of the results of
  applying function(item) on all items."
  [f coll]
  (loop [result [], rest coll]
    (if (empty? rest)
      result
      (recur (conj result (f (first rest))) (rest rest)))))

(defn foldl 
  "Given a function, a vector, and initial accumulator, it folds (reduces)
  each item into the accumulator from the left."
  [f coll acc]
  (loop [current-acc acc, rest coll]
    (if (empty? rest)
      current-acc
      (recur (f current-acc (first rest)) (rest rest)))))

(defn foldr
  "Given a function, a vector, and an initial accumulator, it folds (reduces)
  each item into the accumulator from the right."
  [f coll acc]
  (if (empty? coll)
    acc
    (f (first coll) (foldr f (rest coll) acc))))

(defn reverse-order 
  "Given a vector, it returns a vector with all the original items, but in
  reversed order."
  [coll]
  (loop [result [], rest coll]
    (if (empty? rest)
      (vec result)
      (recur (cons (first rest) result) (rest rest)))))