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
                (contains? pairs ch) (if (empty? @stack)
                                       false
                                       (let [top (peek @stack)]
                                         (if (= top (pairs ch))
                                           (do (swap! stack pop) true)
                                           false)))
                (contains? (set (vals pairs)) ch) (do (swap! stack conj ch) true)
                :else true))))