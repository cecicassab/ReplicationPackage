(ns crypto-square)

(defn normalize-plaintext [text]
  (-> text
      (clojure.string/lower-case)
      (clojure.string/replace #"[^a-z0-9]" "")))

(defn square-size [text]
  (let [length (count text)
        c (Math/ceil (Math/sqrt length))]
    [c (Math/ceil (/ length c))]))

(defn plaintext-segments [text]
  (let [[c r] (square-size text)]
    (->> text
         (partition-all c)
         (map #(apply str %)))))

(defn ciphertext [text]
  (let [[c r] (square-size text)
        segments (plaintext-segments text)]
    (->> (for [i (range c)]
           (apply str (map #(nth % i \space) segments)))
         (clojure.string/join " "))))

(defn normalize-ciphertext [text]
  (-> text
      (clojure.string/replace #"\s+" "")))