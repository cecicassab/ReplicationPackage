(ns crypto-square)

(defn normalize-plaintext [s]
  (-> s
      (clojure.string/lower-case)
      (clojure.string/replace #"[^a-z]" "")))

(defn square-size [s]
  (let [len (count s)]
    (if (zero? len)
      [0 0]
      (let [s (Math/sqrt len)
            r (int (Math/floor s))
            c (int (Math/ceil s))]
        (if (>= (* r c) len)
          [r c]
          [c c])))))

(defn plaintext-segments [s r c]
  (let [total-length (* r c)
        padded (if (< (count s) total-length)
                 (str s (apply str (repeat (- total-length (count s)) \space)))
                 s)]
    (loop [i 0
           result []]
      (if (>= i (count padded))
        result
        (recur (+ i c)
               (conj result (subs padded i (+ i c))))))))

(defn ciphertext [segments]
  (let [c (count (first segments))]
    (apply str
          (for [j (range c)]
            (apply str
                  (for [i (range (count segments))]
                    (get (segments i) j)))))))

(defn normalize-ciphertext [s r c]
  (let [total-length (* r c)
        padded (if (< (count s) total-length)
                 (str s (apply str (repeat (- total-length (count s)) \space)))
                 s)]
    (loop [i 0
           result []]
      (if (>= i (count padded))
        (clojure.string/join " " result)
        (recur (+ i r)
               (conj result (subs padded i (+ i r))))))))