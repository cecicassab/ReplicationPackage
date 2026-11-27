(ns crypto-square)

(defn normalize-plaintext [plaintext]
  (clojure.string/replace (clojure.string/lower-case plaintext) #"[^a-z0-9]" ""))

(defn square-size [plaintext]
  (let [len (count plaintext)]
    (int (Math.ceil (Math.sqrt len)))))

(defn plaintext-segments [plaintext size]
  (partition size plaintext))

(defn ciphertext [plaintext]
  (let [size (square-size plaintext)
        segments (plaintext-segments plaintext size)]
    (apply str (mapcat #(map (fn [row] (nth row % "")) segments) (range size)))))

(defn normalize-ciphertext [ciphertext size]
  (let [len (count ciphertext)
        rows (quot len size)]
    (clojure.string/join " " (partition rows ciphertext))))