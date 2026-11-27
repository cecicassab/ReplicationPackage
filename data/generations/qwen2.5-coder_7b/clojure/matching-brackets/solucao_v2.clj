(ns matching-brackets)

(defn valid?
  "Returns true if the given string has properly matched brackets;
  otherwise, it returns false."
  [s]
  (let [bracket-matches {\] \[ \} \{ \) \(}]
    (loop [chars (seq (filter #{\[ \] \{ \} \( \)} s))
           stack []]
      (cond
        (empty? chars) (empty? stack)
        (contains? bracket-matches (first chars)) (recur (rest chars) (conj stack (first chars)))
        (= (first stack) (bracket-matches (first chars))) (recur (rest chars) (rest stack))
        :else false))))