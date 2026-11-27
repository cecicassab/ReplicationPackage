(ns matching-brackets)

(defn valid?
  "Returns true if the given string has properly matched brackets;
  otherwise, it returns false."
  [s]
  (let [bracket-matches {\( \) \[ \] \{ \}}
        stack (reduce (fn [acc ch]
                        (if (contains? bracket-matches ch)
                          (conj acc ch)
                          (if-let [expected (peek acc)]
                            (if (= expected (bracket-matches ch))
                              (pop acc)
                              (reduced false))
                            (reduced false))))
                      []
                      (filter #{\( \[ \{ \) \] \}} s))]
    (empty? stack)))