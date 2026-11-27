(ns matching-brackets)

(defn valid?
  "Returns true if the given string has properly matched brackets;
  otherwise, it returns false."
  [s]
  (let [closing-to-opening {\')\' \'(\', \'}\' \'{\', \']\' \'[\'}
        stack []]
    (loop [current-stack stack
           chars s]
      (if (empty? chars)
        (empty? current-stack)
        (let [c (first chars)]
          (if (contains? closing-to-opening c)
            (if (empty? current-stack)
              false
              (let [opening (peek current-stack)]
                (if (not= opening (closing-to-opening c))
                  false
                  (recur (pop current-stack) (rest chars))
                  )
                )
              )
            (if (contains? #{\'(\' \'{\' \'[\'} c)
              (recur (conj current-stack c) (rest chars))
              (recur current-stack (rest chars))
              )
            )
          )
        )
      )
    )
  )
)