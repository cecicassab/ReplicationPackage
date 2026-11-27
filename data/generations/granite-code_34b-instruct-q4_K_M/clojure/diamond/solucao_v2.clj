(ns diamond)

(defn diamond
  "Returns a diamond shape pattern for the given letter."
  [letter]
  (let [char-seq (map char (range 65 (int (inc (int letter)))))
        upper-diamond (map #(apply str %) (partition-all 2 1 (interleave char-seq (reverse char-seq))))
        lower-diamond (reverse (butlast upper-diamond))]
    (apply str (interleave (conj upper-diamond (apply str letter)) (conj lower-diamond (apply str letter))))))