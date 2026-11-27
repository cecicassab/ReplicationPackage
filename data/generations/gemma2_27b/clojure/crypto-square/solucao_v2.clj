(ns crypto-square)

(defn normalize-plaintext [text]
  (clojure.string/lower-case (clojure.string/replace text #"[^a-z0-9]" "")))

(defn square-size [text]
  (let [len (count text)
        c (Math/ceil (Math/sqrt len))]
    [c (Math/ceil (/ len c))]))

(defn plaintext-segments [text]
  (let [[c r] (square-size text)]
    (partition c (normalize-plaintext text))))

(defn ciphertext [segments]
  (apply str (map #(apply str %) (apply map vector segments))))

(defn normalize-ciphertext [text]
  (let [segments (plaintext-segments text)
        r (count (first segments))]
    (clojure.string/join " " (partition r (ciphertext segments)))))