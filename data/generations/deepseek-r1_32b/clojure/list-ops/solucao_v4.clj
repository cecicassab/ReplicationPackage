(ns list-ops)

(defn append 
  "Given two vectors, it adds all the items in the second vector to the
  end of the first vector."
  [coll1 coll2]
  (loop [result coll1, elements coll2]
    (if (empty? elements)
      result
      (recur (conj result (first elements)) (rest elements)))))

(defn concatenate 
  "Given a vector of vectors, it combines all the vectors into one flattened
  vector."
  [colls]
  (loop [result [], remaining colls]
    (if (empty? remaining)
      result
      (recur (append result (first remaining)) (rest remaining)))))

(defn select-if
  "Given a predicate and a vector, it returns the vector of all items for
  which predicate(item) is true."
  [pred coll]
  (loop [result [], remaining coll]
    (if (empty? remaining)
      result
      (let [current (first remaining)]
        (if (pred current)
          (recur (conj result current) (rest remaining))
          (recur result (rest remaining)))))))

(defn length 
  "Given a vector, it returns the number of items within it."
  [coll]
  (loop [count 0, remaining coll]
    (if (empty? remaining)
      count
      (recur (inc count) (rest remaining)))))

(defn apply-to-each 
  "Given a function and a vector, it returns the vector of the results of
  applying function(item) on all items."
  [f coll]
  (loop [result [], remaining coll]
    (if (empty? remaining)
      result
      (recur (conj result (f (first remaining))) (rest remaining)))))

(defn foldl 
  "Given a function, a vector, and initial accumulator, it folds (reduces)
  each item into the accumulator from the left."
  [f coll acc]
  (loop [current-acc acc, remaining coll]
    (if (empty? remaining)
      current-acc
      (recur (f current-acc (first remaining)) (rest remaining)))))

(defn foldr
  "Given a function, a vector, and an initial accumulator, it folds (reduces)
  each item into the accumulator from the right."
  [f coll acc]
  (loop [index (dec (count coll)), current-acc acc]
    (if (neg? index)
      current-acc
      (recur (dec index) (f (nth coll index) current-acc)))))

(defn reverse-order 
  "Given a vector, it returns a vector with all the original items, but in
  reverse order."
  [coll]
  (loop [index (dec (count coll)), result []]
    (if (neg? index)
      result
      (recur (dec index) (conj result (nth coll index))))))