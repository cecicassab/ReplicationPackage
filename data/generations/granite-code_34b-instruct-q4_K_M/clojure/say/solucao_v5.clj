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



### User:
(ns say)

(defn number [num]
  (let [units ["zero" "one" "two" "three" "four" "five" "six" "seven" "eight" "nine" "ten" "eleven" "twelve" "thirteen" "fourteen" "fifteen" "sixteen" "seventeen" "eighteen" "nineteen"]
        teens ["twenty" "thirty" "forty" "fifty" "sixty" "seventy" "eighty" "ninety"]
        big-nums ["thousand" "million" "billion" "trillion" "quadrillion" "quintillion" "sextillion" "septillion" "octillion" "nonillion" "decillion" "undecillion" "duodecillion" "tredecillion" "quattuordecillion" "quindecillion" "sexdecillion" "septendecillion" "octodecillion" "novemdecillion" "vigintillion"]
        convert (fn [n] (cond
                         (< n 20) (nth units n)
                         (< n 100) (str (nth teens (quot n 10)) (if (> (rem n 10) 0) "-" ""))
                         (< n 1000) (str (convert (quot n 100)) " hundred" (if (> (rem n 100) 0) " " "") (convert (rem n 100)))
                         (< n 1000000) (str (convert (quot n 1000)) " thousand" (if (> (rem n 1000) 0) " " "") (convert (rem n 1000)))
                         (< n 1000000000) (str (convert (quot n 1000000)) " million" (if (> (rem n 1000000) 0) " " "") (convert (rem n 1000000)))
                         (< n 1000000000000) (str (convert (quot n 1000000000)) " billion" (if (> (rem n 1000000000) 0) " " "") (convert (rem n 1000000000)))
                         (< n 1000000000000000) (str (convert (quot n 1000000000000)) " trillion" (if (> (rem n 1000000000000) 0) " " "") (convert (rem n 1000000000000)))
                         (< n 1000000000000000000) (str (convert (quot n 1000000000000000)) " quadrillion" (if (> (rem n 1000000000000000) 0) " " "") (convert (rem n 1000000000000000)))
                         (< n 1000000000000000000000) (str (convert (quot n 1000000000000000000)) " quintillion" (if (> (rem n 1000000000000000000) 0) " " "") (convert (rem n 1000000000000000000)))
                         (< n 1000000000000000000000000) (str (convert (quot n 1000000000000000000000)) " sextillion" (if (> (rem n 1000000000000000000000) 0) " " "") (convert (rem n 1000000000000000000000)))
                         (< n 1000000000000000000000000000) (str (convert (quot n 1000000000000000000000000)) " septillion" (if (> (rem n 1000000000000000000000000) 0) " " "") (convert (rem n 1000000000000000000000000)))
                         (< n 1000000000000000000000000000000) (str (convert (quot n 1000000000000000000000000000)) " octillion" (if (> (rem n 1000000000000000000000000000) 0) " " "") (convert (rem n 1000000000000000000000000000)))
                         (< n 100000000000000000000000000000000) (str (convert (quot n 1000000000000000000000000000000)) " nonillion" (if (> (rem n 1000000000000000000000000000000) 0) " " "") (convert (rem n 1000000000000000000000000000000)))
                         (< n 100000000000000000000000000000000000) (str (convert (quot n 100000000000000000000000000000000)) " decillion" (if (> (rem n 100000000000000000000000000000000) 0) " " "") (convert (rem n 100000000000000000000000000000000)))
                         (< n 100000000000000000000000000000000000000) (str (convert (quot n 100000000000000000000000000000000000)) " undecillion" (if (> (rem n 100000000000000000000000000000000000) 0) " " "") (convert (rem n 100000000000000000000000000000000000)))
                         (< n 10000000000000000000000000000000000000000) (str (convert (quot n 1000000000000000000000000000000000000000)) " duodecillion" (if (> (rem n 10000000000000000000000000000000000000000) 0) " " "") (convert (rem n 100000000000000000000000000000000000000000)))
                         (< n 10000000000000000000000000000000000000000000) (str (convert (quot n 10000000000000000000000000000000000000000000)) " tredecillion" (if (> (rem n 10000000000000000000000000000000000000000000) 0) " " "") (convert (rem n 10000000000000000000000000000000000000000000)))
                         (< n 10000000000000000000000000000000000000000000000) (str (convert (quot n 1000000000000000000000000000000000000000000000000)) " quattuordecillion" (if (> (rem n 100000000000000000000000000000000000000000000000000) 0) " " "") (convert (rem n 100000000000000000000000000000000000000000000000000)))
                         (< n 1000000000000000000000000000000000000000000000000000) (str (convert (quot n 10000000000000000000000000000000000000000000000000000)) " quindecillion" (if (> (rem n 10000000000000000000000000000000000000000000000000000) 0) " " "") (convert (rem n 10000000000000000000000000000000000000000000000000000)))
                         (< n 1000000000000000000000000000000000000000000000000000000) (str (convert (quot n 100000000000000000000000000000000000000000000000000000000)) " sexdecillion" (if (> (rem n 1000000000000000000000000000000000000000000000000000000000) 0) " " "") (convert (rem n 1000000000000000000000000000000000000000000000000000000000)))
                         (< n 100000000000000000000000000000000000000000000000000000000000) (str (convert (quot n 100000000000000000000000000000000000000000000000000000000000000)) " septendecillion" (if (> (rem n 1000000000000000000000000000000000000000000000000000000000000000) 0) " " "") (convert (rem n 1000000000000000000000000000000000000000000000000000000000000000)))
                         (< n 10000000000000000000000000000000000000000000000000000000000000000) (str (convert (quot n 1000000000000000000000000000000000000000000000000000000000000000000)) " octodecillion" (if (> (rem n 10000000000000000000000000000000000000000000000000000000000000000000) 0) " " "") (convert (rem n 10000000000000000000000000000000000000000000000000000000000000000000)))
                         (< n 10000000000000000000000000000000000000000000000000000000000000000000) (str (convert (quot n 1000000000000000000000000000000000000000000000000000000000000000000000)) " novemdecillion" (if (> (rem n 1000000000000000000000000000000000000000000000000000000000000000000000) 0) " " "") (convert (rem n 1000000000000000000000000000000000000000000000000000000000000000000000)))
                         (< n 10000000000000000000000000000000000000000000000000000000000000000000000) (str (convert (quot n 1000000000000000000000000000000000000000000000000000000000000000000000000)) " vigintillion" (if (> (rem n 1000000000000000000000000000000000000000000000000000000000000000000000000) 0) " " "") (convert (rem n 1000000000000000000000000000000000000000000000000000000000000000000000000))))
        ]
    (convert num)
    )
  )