(ns matching-brackets)

(defn valid?
  "Returns true if the given string has properly matched brackets;
  otherwise, it returns false."
  [s]
  (let [bracket-pairs {\( \) \[ \] \{ \}}
        stack (atom [])]
    (every? (fn [char]
               (cond
                 (contains? bracket-pairs char)
                 (swap! stack conj char)
                 (contains? (set (vals bracket-pairs)) char)
                 (if-let [expected (peek @stack)]
                   (and (not (empty? @stack))
                        (= char (bracket-pairs expected))
                        (swap! stack pop))
                   false)
                 :else true))
             (filter (fn [char] (contains? (clojure.set/union (set (keys bracket-pairs)) (set (vals bracket-pairs))) char)) s))
    (empty? @stack)))