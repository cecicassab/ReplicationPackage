(ns crypto-square)

(defn normalize-plaintext [text]
  (clojure.string/lower-case (clojure.string/replace text #"[^a-z0-9]" "")))

(defn square-size [text]
  (let [len (count text)
        c (int (Math/ceil (Math/sqrt len)))
        r (int (Math/floor (Math/sqrt len)))]
    (if (>= (* c r) len)
      [r c]
      [c (inc c)])))

(defn plaintext-segments [text]
  (let [[r c] (square-size text)]
    (partition c (normalize-plaintext text))))

(defn ciphertext [segments]
  (apply str (map #(apply str %) (apply map vector segments))))

(defn normalize-ciphertext [text]
  (let [[r c] (square-size text)
        chunks (partition r (ciphertext (plaintext-segments text)))]
    (clojure.string/join " " (map #(str % (if (< (count %) c) " " "")) chunks))))