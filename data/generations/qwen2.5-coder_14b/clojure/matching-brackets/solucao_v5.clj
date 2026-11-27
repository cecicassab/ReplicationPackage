(ns matching-brackets)

(defn valid?
  "Returns true if the given string has properly matched brackets;
  otherwise, it returns false."
  [s]
  (let [bracket-map {\] \[ \} \{ \) \(}
        stack (atom [])]
    (every? true?
            (for [ch s]
              (cond
                (contains? bracket-map ch)
                (if (and (seq @stack) (= (peek @stack) (bracket-map ch)))
                  (do (pop! stack) true)
                  false)
                (or (= ch \[) (= ch \{) (= ch \())
                (do (push! stack ch) true)
                :else true)))
    (empty? @stack)))