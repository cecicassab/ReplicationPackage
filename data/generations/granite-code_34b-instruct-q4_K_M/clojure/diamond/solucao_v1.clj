(ns diamond)

(defn diamond
  "Returns a diamond shape pattern for the given letter."
  [letter]
  (let [char-code (int \A)
        start-code (+ (int letter) 1 - char-code)
        end-code (- (int letter) char-code)
        codes (range start-code (inc end-code))
        abs-codes (map #(- % start-code) codes)
        abs-codes-double (map #(* 2 %) abs-codes)
        abs-codes-double-inc (map inc abs-codes-double)
        abs-codes-double-exc (map #(- % 1) abs-codes-double)
        abs-codes-double-exc-rev (reverse abs-codes-double-exc)
        abs-codes-double-all (concat abs-codes-double-inc abs-codes-double-exc-rev)
        abs-codes-double-all-str (map #(apply str (repeat % " ")) abs-codes-double-all)
        abs-codes-char (map char (map #(+ % char-code) codes))
        abs-codes-char-str (map #(apply str %) abs-codes-char)
        abs-codes-all (concat abs-codes-char-str abs-codes-char-str)
        abs-codes-all-str (map #(apply str %) abs-codes-all)
        abs-codes-all-str-rev (reverse abs-codes-all-str)
        abs-codes-all-str-double (concat abs-codes-all-str abs-codes-all-str-rev)
        abs-codes-all-str-double-str (map #(apply str %) abs-codes-all-str-double)
        abs-codes-all-str-double-str-with-new-lines (apply str (interpose "\n" abs-codes-all-str-double-str))]
    abs-codes-all-str-double-str-with-new-lines))