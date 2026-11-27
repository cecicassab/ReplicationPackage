(ns diamond)

(defn diamond
  "Returns a diamond shape pattern for the given letter."
  [letter]
  (let [n (- (int letter) 64)
        height (- (* 2 n) 1)
        width height
        center (quot (dec width) 2)
        rows (for [i (range height)]
               (let [d (min i (- height 1 i))
                     letter-char (char (+ (int \A) d))
                     pos1 (- center d)
                     pos2 (+ center d)]
                 (-> (vec (repeat width \space))
                     (assoc pos1 letter-char)
                     (if (not= pos1 pos2) (assoc pos2 letter-char) identity)
                     (apply str)))))]
    (join "\n" rows)))