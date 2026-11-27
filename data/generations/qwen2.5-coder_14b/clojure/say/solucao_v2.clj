(ns say)

(defn number [num]
  (let [units ["zero" "one" "two" "three" "four" "five" "six" "seven" "eight" "nine"]
        teens ["ten" "eleven" "twelve" "thirteen" "fourteen" "fifteen" "sixteen" "seventeen" "eighteen" "nineteen"]
        tens ["zero" "ten" "twenty" "thirty" "forty" "fifty" "sixty" "seventy" "eighty" "ninety"]
        thousands ["thousand" "million" "billion"]
        chunk-size 3
        chunk-names (concat (repeat (count thousands)) [""])

        to-words [num]
          (cond
            (zero? num) ""
            (< num 10) (nth units num)
            (< num 20) (nth teens (- num 10))
            (< num 100) (str (nth tens (quot num 10)) (if (zero? (rem num 10)) "" (str "-" (nth units (rem num 10)))))
            :else (str (nth units (quot num 100)) " hundred" (if (zero? (rem num 100)) "" (str " " (to-words (rem num 100))))))

        chunked [num]
          (loop [n num res []]
            (if (zero? n)
              res
              (recur (quot n 1000) (conj res (rem n 1000)))))

        say-chunk [chunk i]
          (let [chunk-str (to-words chunk)]
            (if (and (not-empty chunk-str) (not= i 0))
              (str chunk-str " " (nth thousands i))
              chunk-str))

        say-number [num]
          (let [chunks (chunked num)]
            (clojure.string/join " " (for [[chunk i] (map vector (reverse chunks) (range))]
                                      (say-chunk chunk i))))]
    (say-number num)))