(ns crypto-square)

(defn normalize-plaintext [plaintext]
  (-> plaintext
      (clojure.string/replace #"[\W_]" "")
      (clojure.string/lower-case)))

(defn square-size [plaintext]
  (let [n (count (normalize-plaintext plaintext))]
    (loop [r 1]
      (if (<= (* r (inc r)) n)
        (recur (inc r))
        r))))

(defn plaintext-segments [plaintext]
  (let [n (count (normalize-plaintext plaintext))
        r (square-size plaintext)]
    (partition r (str/join (take n (cycle (normalize-plaintext plaintext)))))))

(defn ciphertext [plaintext]
  (apply str (interpose " " (map #(apply str %) (plaintext-segments plaintext)))))

(defn normalize-ciphertext [ciphertext]
  (apply str (interpose " " (partition (square-size (normalize-plaintext ciphertext)) ciphertext))))