(ns crypto-square)

(defn normalize-plaintext [text]
  (clojure.string/lower-case (clojure.string/replace text #"[^a-z0-9]" "")))

(defn square-size [text]
  (let [length (count text)
        c (Math/ceil (Math/sqrt length))]
    [c (Math/ceil (/ length c))]))

(defn plaintext-segments [text]
  (let [[c r] (square-size text)
        normalized (normalize-plaintext text)]
    (map #(subs normalized (* % r) (min (+ (* % r) r) (count normalized))) (range c))))

(defn ciphertext [text]
  (let [[c r] (square-size text)
        segments (plaintext-segments text)]
    (apply str (for [i (range r)] (apply str (map #(nth % i \space) segments))))))

(defn normalize-ciphertext [text]
  (clojure.string/join " " (re-seq #".{1,7}" (ciphertext text))))