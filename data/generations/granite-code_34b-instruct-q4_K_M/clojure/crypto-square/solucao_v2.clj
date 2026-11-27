(ns crypto-square)

(defn normalize-plaintext [plaintext]
  (-> plaintext
      (clojure.string/replace #"[^a-z0-9]" "")
      (clojure.string/lower-case)))

(defn square-size [plaintext]
  (let [text-length (count (normalize-plaintext plaintext))]
    (loop [size 1]
      (if (and (>= (* size size) text-length)
               (>= size (/ text-length size))
               (<= (- size (int (/ text-length size))) 1))
        size
        (recur (inc size))))))

(defn plaintext-segments [plaintext]
  (let [text (normalize-plaintext plaintext)
        size (square-size plaintext)]
    (partition size (str/join (repeat (- (* size size) (count text)) \space) text))))

(defn ciphertext [plaintext]
  (apply str (map #(apply str %) (apply map str (plaintext-segments plaintext)))))

(defn normalize-ciphertext [plaintext]
  (let [size (square-size plaintext)]
    (-> (ciphertext plaintext)
        (partition size)
        (map #(apply str (concat % (repeat (- size (count %)) \space))))
        (clojure.string/join " "))))