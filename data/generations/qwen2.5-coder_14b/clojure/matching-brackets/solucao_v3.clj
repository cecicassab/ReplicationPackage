(ns matching-brackets)

(defn valid?
  "Returns true if the given string has properly matched brackets;
  otherwise, it returns false."
  [s]
  (let [pairs {\] \[ \} \{ \) \(}
        stack (atom [])]
    (every? true?
            (for [ch s]
              (cond
                (contains? pairs ch) (if (and (seq @stack) (= (peek @stack) (pairs ch)))
                                      (do (pop! stack) true)
                                      false)
                (contains? (set (vals pairs)) ch) (do (push! stack ch) true)
                :else true)))
    (empty? @stack)))