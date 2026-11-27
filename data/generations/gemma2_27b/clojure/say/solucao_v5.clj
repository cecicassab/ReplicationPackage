(ns say)

(defn number [num]
  (if (= num 0)
    "zero"
    (let [ones {"0" "zero" "1" "one" "2" "two" "3" "three" "4" "four" "5" "five" "6" "six" "7" "seven" "8" "eight" "9" "nine"}
          teens {"10" "ten" "11" "eleven" "12" "twelve" "13" "thirteen" "14" "fourteen" "15" "fifteen" "16" "sixteen" "17" "seventeen" "18" "eighteen" "19" "nineteen"}
          tens {"2" "twenty" "3" "thirty" "4" "forty" "5" "fifty" "6" "sixty" "7" "seventy" "8" "eighty" "9" "ninety"}
          scales ["" "thousand" "million" "billion" "trillion"]]
      (loop [n num
             scale 0
             result []]
        (if (< n 1000)
          (let [hundreds (quot n 100)
                remainder (mod n 100)]
            (if (> hundreds 0)
              (conj! result (str (ones (str hundreds)) " hundred"))
              nil)
            (if (> remainder 0)
              (if (< remainder 20)
                (conj! result (teens (str remainder)))
                (let [tens-digit (quot remainder 10)
                      ones-digit (mod remainder 10)]
                  (conj! result (str (tens (str tens-digit)) (if (> ones-digit 0) (str "-" (ones (str ones-digit))) ""))))
              nil)
            (if (empty? result)
              "zero"
              (apply str (reverse result))))
          (recur (quot n 1000) (inc scale) (conj result (number (mod n 1000)) (scales scale)))))))))