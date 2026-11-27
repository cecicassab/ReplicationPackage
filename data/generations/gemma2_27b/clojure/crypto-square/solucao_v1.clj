(ns crypto-square)

(defn normalize-plaintext [text]
  (clojure.string/lower-case (clojure.string/replace text #"[\s\p{Punct}]" "")))

(defn square-size [text]
  (let [len (count text)
        c (Math/ceil (Math/sqrt len))]
    (if (> (* c (dec c)) len)
      [c (dec c)]
      [c c])))

(defn plaintext-segments [text]
  (let [[cols rows] (square-size text)]
    (partition cols text)))

(defn ciphertext [text]
  (apply str (map #(apply str %) (apply map vector (plaintext-segments text)))))

(defn normalize-ciphertext [text]
  (let [len (count text)
        [cols rows] (square-size text)]
    (clojure.string/join " " (partition cols (ciphertext text)))))