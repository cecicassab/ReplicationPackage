(defn convert
  "Converts a number to its corresponding string of raindrop sounds."
  [num]
  (cond
    (zero? (mod num 3)) (str "Pling" (if (or (zero? (mod num 5)) (zero? (mod num 7))) "" (convert (quot num 3))))
    (zero? (mod num 5)) (str "Plang" (if (or (zero? (mod num 3)) (zero? (mod num 7))) "" (convert (quot num 5))))
    (zero? (mod num 7)) (str "Plong" (if (or (zero? (mod num 3)) (zero? (mod num 5))) "" (convert (quot num 7))))
    :else (str num)))