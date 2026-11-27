(ns matching-brackets)

(defn valid?
  "Returns true if the given string has properly matched brackets;
  otherwise, it returns false."
  [s]
  (let [bracket-pairs {\( \) \[ \] \{ \}}
        stack (reduce (fn [acc ch]
                        (cond
                          (contains? bracket-pairs ch) (conj acc ch)
                          (some #{ch} (vals bracket-pairs)) (if (and (seq acc) (= (bracket-pairs (first acc)) ch))
                                                              (rest acc)
                                                              (reduced false))
                          :else acc))
                      []
                      s)]
    (empty? stack)))