(ns matching-brackets)

(defn valid?
  "Returns true if the given string has properly matched brackets;
  otherwise, it returns false."
  [s]
  (let [pairs {\] \[ \} \{ \) \(}
        stack (atom [])]
    (every? (fn [c]
              (cond
                (contains? pairs c) (if (= (peek @stack) (pairs c))
                                      (do (pop! stack) true)
                                      false)
                (contains? (set (vals pairs)) c) (do (conj! stack c) true)
                :else true))
            s)
    (empty? @stack)))