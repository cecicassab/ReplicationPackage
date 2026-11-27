(ns matching-brackets)

(defn valid?
  "Returns true if the given string has properly matched brackets;
  otherwise, it returns false."
  [s]
  (let [bracket-map {\) \(
                     \} \{
                     \] \[}]
    (loop [stack []
           chars (seq s)]
      (if (seq chars)
        (let [c (first chars)]
          (cond
            (contains? #{\{ \[ \(} c)
              (recur (conj stack c) (rest chars))
            (contains? #{\} \] \)} c)
              (if (empty? stack)
                false
                (let [top (peek stack)]
                  (if (= top (get bracket-map c))
                    (recur (pop stack) (rest chars))
                    false)))
              )
            :else
              (recur stack (rest chars))))
        (empty? stack)))))