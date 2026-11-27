(ns crypto-square)

(defn normalize-plaintext [text]
  (clojure.string/lower-case (clojure.string/replace text #"[^a-z0-9]" "")))

(defn square-size [text]
  (let [text-length (count text)
        col (Math/ceil (Math/sqrt text-length))]
    [col (Math/ceil (/ text-length col))]))

(defn plaintext-segments [text]
  (let [[col row] (square-size text)]
    (partition col (normalize-plaintext text))))

(defn ciphertext [text]
  (apply str (apply interleave (plaintext-segments text))))

(defn normalize-ciphertext [text]
  (let [[col row] (square-size text)]
    (clojure.string/join " " (partition col (ciphertext text)))))