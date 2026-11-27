(ns diamond)

(defn diamond
  "Returns a diamond shape pattern for the given letter."
  [letter]
  (let [char-seq (map char (range 65 (int (inc letter))))
        upper-diamond (map #(apply str %) (partition-all 2 1 (interleave char-seq (repeat \space))))
        lower-diamond (reverse (drop 1 (drop-last upper-diamond)))]
    (apply str (interleave upper-diamond (concat (repeat (str \newline)) lower-diamond)))))