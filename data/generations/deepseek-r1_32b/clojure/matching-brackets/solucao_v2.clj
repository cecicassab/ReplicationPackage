(ns matching-brackets)

(defn valid?
  "Returns true if the given string has properly matched brackets;
  otherwise, it returns false."
  [s]
  (let [closing-to-opening {\) '(', \} '{', \] '['}
        opening (set (vals closing-to-opening))]
    (loop [stack []
           chars (seq s)]
      (if (nil? chars)
        (empty? stack)
        (let [c (first chars)]
          (if (contains? opening c)
            (recur (conj stack c) (rest chars))
            (if (contains? closing-to-opening c)
              (if (empty? stack)
                false
                (let [top (peek stack)]
                  (if (= top (closing-to-opening c))
                    (recur (pop stack) (rest chars))
                    false))
                )
              (recur stack (rest chars))
              )
            )
          )
        )
      )
    )
  )