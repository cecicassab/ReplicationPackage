(ns crypto-square)

(defn normalize-plaintext [text]
  (-> text
      (clojure.string/lower-case)
      (clojure.string/replace #"[^a-z0-9]" "")))

(defn square-size [text]
  (let [length (count text)
        sqrt (Math/sqrt length)]
    (let [r (int sqrt)
          c (if (zero? (rem length r)) r (inc r))]
      [r c])))

(defn plaintext-segments [text]
  (let [[r c] (square-size text)
        normalized (normalize-plaintext text)]
    (map #(subs normalized (* % c) (min (+ (* % c) c) (count normalized))) (range r))))

(defn ciphertext [text]
  (let [[r c] (square-size text)
        segments (plaintext-segments text)]
    (apply str (for [i (range c)]
                (apply str (for [j (range r)]
                            (nth (nth segments j) i ""))))))

(defn normalize-ciphertext [text]
  (let [ciphertext (ciphertext text)
        [r c] (square-size text)]
    (clojure.string/join " " (map #(subs ciphertext (* % r) (+ (* % r) r)) (range c)))))