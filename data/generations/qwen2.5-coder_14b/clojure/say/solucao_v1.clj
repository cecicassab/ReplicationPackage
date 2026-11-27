(ns say)

(defn number [num]
  (let [units ["zero" "one" "two" "three" "four" "five" "six" "seven" "eight" "nine"]
        teens ["ten" "eleven" "twelve" "thirteen" "fourteen" "fifteen" "sixteen" "seventeen" "eighteen" "nineteen"]
        tens ["zero" "ten" "twenty" "thirty" "forty" "fifty" "sixty" "seventy" "eighty" "ninety"]
        thousands ["thousand" "million" "billion"]
        num-str (str num)
        len (count num-str)
        chunks (partition-all 3 (reverse (map #(Character/digit % 10) num-str)))
        chunk-words (fn [chunk]
                     (let [h (quot chunk 100)
                           t (quot (rem chunk 100) 10)
                           u (rem chunk 10)]
                       (cond
                         (zero? chunk) ""
                         (and (zero? h) (zero? t)) (units u)
                         (zero? h) (if (= t 1)
                                    (teens u)
                                    (str (tens t) (if (zero? u) "" (str "-" (units u)))))
                         :else (str (units h) " hundred" (if (or (zero? t) (and (= t 1) (zero? u))) "" (str " " (chunk-words (rem chunk 100)))))))]
    (clojure.string/join " "
                         (filter not-empty
                                 (map-indexed (fn [i chunk]
                                                (let [word (chunk-words chunk)]
                                                  (if (and (not-empty word) (< i (dec (count chunks))))
                                                    (str word " " (thousands (- (dec (count chunks)) i)))
                                                    word)))
                                              chunks)))))