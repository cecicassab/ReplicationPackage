(ns crypto-square)

(defn normalize-plaintext [text]
  (clojure.string/replace (clojure.string/lower-case text) #"[^a-z0-9]" ""))

(defn square-size [text]
  (let [len (count text)]
    (if (zero? len) 0
        (let [root (int (Math/sqrt len))]
          (if (>= (* root root) len) root (inc root))))))

(defn plaintext-segments [text size]
  (partition size text))

(defn ciphertext [text]
  (let [size (square-size text)
        segments (plaintext-segments text size)]
    (apply str (mapcat #(map (fn [col] (nth col % "")) segments) (range size)))))

(defn normalize-ciphertext [text size]
  (let [len (count text)
        rows (quot len size)]
    (clojure.string/join " " (partition rows text))))