(defn valid?
  "Returns true if the given string has properly matched brackets;
  otherwise, it returns false."
  [s]
  (let [bracket-pairs {'{' '}','[' ']', '(' ')'}
        stack []]
    (loop [i 0]
      (if (>= i (count s))
        (empty? stack)
        (let [char (nth s i)]
          (if (contains? bracket-pairs char)
            (recur (inc i) (conj stack char))
            (if (and (not (empty? stack)) (contains? bracket-pairs (peek stack)) (= char (bracket-pairs (peek stack))))
              (recur (inc i) (pop stack))
              (recur (inc i) stack)))))))