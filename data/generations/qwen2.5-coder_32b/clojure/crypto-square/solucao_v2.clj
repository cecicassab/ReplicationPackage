(ns crypto-square)

(defn normalize-plaintext [text]
  (clojure.string/replace (clojure.string/lower-case text) #"[^a-z0-9]" ""))

(defn square-size [plaintext]
  (let [length (count plaintext)
        c (Math/ceil (Math/sqrt length))]
    [(int c) (int (Math/ceil (/ length c)))]))

(defn plaintext-segments [plaintext]
  (let [[c _] (square-size plaintext)]
    (partition c c (concat plaintext (repeat \space)))))

(defn ciphertext [plaintext]
  (let [segments (plaintext-segments plaintext)
        [c r] (square-size plaintext)]
    (apply str (for [col (range c)]
                 (for [row (range r)]
                   (nth (nth segments row) col))))))

(defn normalize-ciphertext [plaintext]
  (let [[c _] (square-size plaintext)
        raw-ciphertext (ciphertext plaintext)]
    (clojure.string/join " " (partition c c raw-ciphertext))))