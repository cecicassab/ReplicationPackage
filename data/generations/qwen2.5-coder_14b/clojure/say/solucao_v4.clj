(ns say)

(defn number [num]
  (let [units ["zero" "one" "two" "three" "four" "five" "six" "seven" "eight" "nine"]
        teens ["ten" "eleven" "twelve" "thirteen" "fourteen" "fifteen" "sixteen" "seventeen" "eighteen" "nineteen"]
        tens ["zero" "ten" "twenty" "thirty" "forty" "fifty" "sixty" "seventy" "eighty" "ninety"]
        thousands ["thousand" "million" "billion"]
        chunk-size 3
        chunk-names (concat (repeat chunk-size "") thousands)
        to-words [units teens tens]
        chunk-to-words (fn [chunk]
                        (let [hundreds (quot chunk 100)
                              remainder (rem chunk 100)
                              tens (quot remainder 10)
                              ones (rem remainder 10)]
                          (cond
                            (zero? chunk) ""
                            (and (zero? hundreds) (< remainder 10)) (nth units ones)
                            (and (zero? hundreds) (< remainder 20)) (nth teens (- remainder 10))
                            (and (zero? hundreds) (zero? ones)) (nth tens tens)
                            (and (zero? hundreds) (> tens 1)) (str (nth tens tens) "-" (nth units ones))
                            :else (str (nth units hundreds) " hundred" (if (or (zero? remainder) (= remainder 10)) "" " ") (chunk-to-words remainder)))))
        number-to-chunks (fn [num]
                           (loop [n num chunks []]
                             (if (zero? n)
                               (reverse chunks)
                               (recur (quot n 1000) (conj chunks (rem n 1000))))))
        chunks (number-to-chunks num)]
    (clojure.string/join " " (filter not-empty (map-indexed (fn [i chunk]
                                                             (let [word (chunk-to-words chunk)
                                                                   name (nth chunk-names i)]
                                                               (if (and (not-empty word) (not-empty name))
                                                                 (str word " " name)
                                                                 word)))
                                                           chunks)))))