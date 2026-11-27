(ns say)

(defn number [num]
  (let [units ["zero" "one" "two" "three" "four" "five" "six" "seven" "eight" "nine"]
        teens ["ten" "eleven" "twelve" "thirteen" "fourteen" "fifteen" "sixteen" "seventeen" "eighteen" "nineteen"]
        tens ["" "" "twenty" "thirty" "forty" "fifty" "sixty" "seventy" "eighty" "ninety"]
        thousands ["" "thousand" "million" "billion"]
        to-words ["" "hundred"]
        chunk-size 3
        chunkify (fn [n]
                  (loop [n n res []]
                    (if (zero? n)
                      res
                      (recur (quot n 1000) (conj res (mod n 1000))))))
        say-chunk (fn [n]
                   (let [h (quot n 100)
                         r (mod n 100)]
                     (cond
                       (zero? n) ""
                       (and (zero? h) (< r 10)) (units r)
                       (and (zero? h) (< r 20)) (teens (- r 10))
                       (zero? r) (str (units h) " " (to-words 1))
                       :else (str (units h) " " (to-words 1) " " (if (< r 10) (str (units r)) (str (tens (quot r 10)) (if (zero? (mod r 10)) "" (str " " (units (mod r 10)))))))))
        say-number (fn [n]
                     (let [chunks (chunkify n)
                           words (map say-chunk chunks)
                           indexed-words (map-indexed vector words)
                           non-empty-words (filter (fn [[i w]] (not (empty? w))) indexed-words)
                           with-thousands (map (fn [[i w]] (str w (if (and (not= i 0) (not (empty? w))) (str " " (thousands (- (count chunks) i 1))) "")) non-empty-words)]
                       (clojure.string/join " " with-thousands)))]
    (say-number num)))