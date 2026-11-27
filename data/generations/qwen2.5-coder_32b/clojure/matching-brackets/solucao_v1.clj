(ns matching-brackets)

(defn valid?
  "Returns true if the given string has properly matched brackets;
  otherwise, it returns false."
  [s]
  (let [pairs {\] \[ \} \{ \) \(}]
        stack (atom [])]
    (doseq [c s]
      (cond
        (contains? pairs c) (if (= (peek @stack) (pairs c))
                              (swap! stack pop)
                              (swap! stack conj c))
        (contains? (set (vals pairs)) c) (swap! stack conj c)))
    (empty? @stack)))