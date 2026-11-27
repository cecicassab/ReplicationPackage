### User:
You are a Software Engineer specialized in CLOJURE. You rigorously adopt the Functional paradigm.

Solve the following programming challenge:

--- INSTRUCTIONS ---
# Instructions

Given a number, your task is to express it in English words exactly as your friend should say it out loud.
Yaʻqūb expects to use numbers from 0 up to 999,999,999,999.

Examples:

- 0 → zero
- 1 → one
- 12 → twelve
- 123 → one hundred twenty-three
- 1,234 → one thousand two hundred thirty-four

--- END OF INSTRUCTIONS ---

--- STARTER CODE / REQUIRED SIGNATURE ---
(ns say)

(defn number [num] ;; <- arglist goes here
  ;; your code goes here
)

--- END OF STARTER CODE ---

CRITICAL: You MUST keep the exact function/class/method names and parameters from the starter code above.

Strict rules for your answer:
1. Return ONLY the implementation code inside ```clojure ... ```.
2. Do NOT change function/class signatures specified in the starter code.
3. Don't write any explanation, introduction, or text outside the block of code.



(defn number [num]
  (let [num-to-english (fn [num]
                         (cond (= num 0) "zero"
                               (= num 1) "one"
                               (= num 2) "two"
                               (= num 3) "three"
                               (= num 4) "four"
                               (= num 5) "five"
                               (= num 6) "six"
                               (= num 7) "seven"
                               (= num 8) "eight"
                               (= num 9) "nine"
                               (= num 10) "ten"
                               (= num 11) "eleven"
                               (= num 12) "twelve"
                               (= num 13) "thirteen"
                               (= num 14) "fourteen"
                               (= num 15) "fifteen"
                               (= num 16) "sixteen"
                               (= num 17) "seventeen"
                               (= num 18) "eighteen"
                               (= num 19) "nineteen"
                               (= num 20) "twenty"
                               (= num 30) "thirty"
                               (= num 40) "forty"
                               (= num 50) "fifty"
                               (= num 60) "sixty"
                               (= num 70) "seventy"
                               (= num 80) "eighty"
                               (= num 90) "ninety"))]
    (cond
      (and (>= num 0) (< num 20)) (num-to-english num)
      (and (>= num 20) (< num 100)) (str (num-to-english (quot num 10)) " " (num-to-english (* 10 (rem num 10))))
      (and (>= num 100) (< num 1000)) (str (num-to-english (quot num 100)) " hundred " (number (rem num 100)))
      (and (>= num 1000) (< num 1000000)) (str (number (quot num 1000)) " thousand " (number (rem num 1000)))
      (and (>= num 1000000) (< num 1000000000)) (str (number (quot num 1000000)) " million " (number (rem num 1000000)))
      (and (>= num 1000000000) (< num 1000000000000)) (str (number (quot num 1000000000)) " billion " (number (rem num 1000000000))))))