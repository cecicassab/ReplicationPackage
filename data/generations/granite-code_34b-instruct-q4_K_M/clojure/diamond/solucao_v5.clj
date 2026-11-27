(ns diamond)

(defn diamond
  "Returns a diamond shape pattern for the given letter."
  [letter]
  (let [char-seq (map char (range 65 (int (inc letter))))
        upper-diamond (map (fn [c] (apply str (interpose \space (concat (repeat (- (int letter) (int c)) \space) (repeat 1 c) (repeat (- (* 2 (int c) - 128) 2) \space)))))) char-seq)
        lower-diamond (reverse (drop-last upper-diamond))
        diamond-pattern (concat upper-diamond lower-diamond)]
    (clojure.string/join \newline diamond-pattern)))