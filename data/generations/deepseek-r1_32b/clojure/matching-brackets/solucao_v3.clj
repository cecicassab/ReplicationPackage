(ns matching-brackets)

(defn valid?
  "Returns true if the given string has properly matched brackets;
  otherwise, it returns false."
  [s]
  (let [allowed #{\{ \} \( \) \[ \]}
        filtered (filter (fn [c] (contains? allowed c)) s)
        closing->opening {\) \(, \} \{, \] \[}
        stack []]
    (loop [chars filtered, stack stack]
      (if (empty? chars)
        (empty? stack)
        (let [c (first chars)]
          (if (contains? #{\{ \( \[} c)
            (recur (rest chars) (conj stack c))
            (if (empty? stack)
              false
              (let [top (peek stack)]
                (if (= top (closing->opening c))
                  (recur (rest chars) (pop stack))
                  false)))))))))