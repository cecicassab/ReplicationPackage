(ns crypto-square)

(defn normalize-plaintext [text]
  (clojure.string/replace (clojure.string/lower-case text) #"[^a-z0-9]" ""))

(defn square-size [text]
  (let [len (count text)]
    (if (zero? len) 0
        (let [sqrt (int (Math/sqrt len))]
          (if (>= (* sqrt sqrt) len) sqrt (inc sqrt))))))

(defn plaintext-segments [text size]
  (partition size text))

(defn ciphertext [text]
  (let [norm-text (normalize-plaintext text)
        size (square-size norm-text)
        segments (plaintext-segments norm-text size)]
    (apply str (mapcat (fn [col] (map #(nth % col) segments)) (range size)))))

(defn normalize-ciphertext [text size]
  (let [len (count text)
        rows (quot len size)]
    (clojure.string/join " " (partition rows text))))