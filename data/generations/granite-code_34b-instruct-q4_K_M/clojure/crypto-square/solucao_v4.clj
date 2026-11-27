(ns crypto-square)

(defn normalize-plaintext [plaintext]
  (clojure.string/replace (clojure.string/lower-case plaintext) #"[^a-z]" ""))

(defn square-size [plaintext]
  (let [n (count (normalize-plaintext plaintext))]
    (loop [c 1]
      (if (and (>= (* c c) n) (>= c (/ n c)) (<= (- c (int (/ n c))) 1))
        c
        (recur (inc c))))))

(defn plaintext-segments [plaintext]
  (let [n (count (normalize-plaintext plaintext))
        c (square-size plaintext)]
    (partition c (str/join (take (apply max 0 (- n (* c c))) (repeat \space)) (normalize-plaintext plaintext)))))

(defn ciphertext [plaintext]
  (apply str (interpose " " (map #(apply str %) (plaintext-segments plaintext)))))

(defn normalize-ciphertext [ciphertext]
  (clojure.string/replace ciphertext #" " ""))