(defn valid?
  "Returns true if the given string has properly matched brackets;
  otherwise, it returns false."
  [s]
  (let [bracket-pairs {'{' '}','[' ']', '(' ')'}
        stack []]
    (loop [chars (seq s)]
      (if (empty? chars)
        (empty? stack)
        (let [char (first chars)]
          (if (contains? bracket-pairs char)
            (recur (rest chars) (conj stack char))
            (if (and (not (empty? stack)) (contains? bracket-pairs (peek stack)) (== char (bracket-pairs (peek stack))))
              (recur (rest chars) (pop stack))
              (recur (rest chars) stack)))))))