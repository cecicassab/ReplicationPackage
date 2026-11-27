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



### Programmer:
(ns say)

(defn number [num]
  (let [ones ["", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"]
        teens ["", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"]
        tens ["", "ten", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"]
        big-nums ["", "thousand", "million", "billion", "trillion"]
        num-to-words (fn [num]
                       (cond
                         (< num 10) (nth ones num)
                         (< num 20) (nth teens (- num 10))
                         (< num 100) (str (nth tens (quot num 10)) " " (num-to-words (rem num 10)))
                         (< num 1000) (str (num-to-words (quot num 100)) " hundred " (num-to-words (rem num 100)))
                         (< num 1000000) (str (num-to-words (quot num 1000)) " " (nth big-nums (quot (rem (quot num 1000) 1000) 1000)) " " (num-to-words (rem (quot num 1000) 1000)))
                         (< num 1000000000) (str (num-to-words (quot num 1000000)) " million " (num-to-words (rem num 1000000)))
                         (< num 1000000000000) (str (num-to-words (quot num 1000000000)) " billion " (num-to-words (rem num 1000000000)))
                         (< num 1000000000000000) (str (num-to-words (quot num 1000000000000)) " trillion " (num-to-words (rem num 1000000000000)))))
        ]
    (num-to-words num)))