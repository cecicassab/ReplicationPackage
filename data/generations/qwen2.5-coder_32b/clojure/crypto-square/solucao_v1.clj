(ns crypto-square)

(defn normalize-plaintext [text]
  (clojure.string/replace (clojure.string/lower-case text) #"[^a-z0-9]" ""))

(defn square-size [text]
  (let [length (count text)
        c (Math/ceil (Math/sqrt length))]
    [(int c) (int (Math/ceil (/ length c)))]))

(defn plaintext-segments [text]
  (let [[c _] (square-size text)
        padded-text (apply str (concat text (repeat (- (* c (second (square-size text))) (count text)) \space)))]
    (partition c padded-text)))

(defn ciphertext [text]
  (let [[c r] (square-size text)
        segments (plaintext-segments text)]
    (apply str (for [col (range c)]
                 (apply str (for [row (range r)]
                              (nth (nth segments row) col)))))))

(defn normalize-ciphertext [text]
  (let [[c _] (square-size text)
        encoded (ciphertext text)]
    (clojure.string/join " " (partition c encoded))))