(ns matching-brackets)

(defn valid?
  "Returns true if the given string has properly matched brackets;
  otherwise, it returns false."
  [s]
  (let [filtered (filter (fn [c] (contains? #{\{ \( \[ \} \) \]} c)) s)]
    (loop [stack [] chars filtered]
      (if (empty? chars)
        (empty? stack)
        (let [c (first chars)]
          (if (contains? #{\{ \( \[} c)
            (recur (conj stack c) (rest chars))
            (if (empty? stack)
              false
              (let [expected (get {\} \{ \) \( \] \[} c)]
                (if (not= expected (peek stack))
                  false
                  (recur (pop stack) (rest chars))))))))))))