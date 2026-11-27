(ns crypto-square)

(defn normalize-plaintext [text]
  (->> text
       (clojure.string/replace #"[^a-z0-9]" "")
       (clojure.string/lower-case)))

(defn square-size [text]
  (let [n (count (normalize-plaintext text))]
    (loop [r 1]
      (let [c (int (Math/ceil (/ n r)))]
        (if (and (<= (* r c) n)
                 (<= c (+ r 1)))
          [r c]
          (recur (inc r)))))))

(defn plaintext-segments [text]
  (let [[r c] (square-size text)]
    (partition c (normalize-plaintext text))))

(defn ciphertext [text]
  (apply str
         (interpose " "
                    (map #(apply str %)
                         (plaintext-segments text)))))

(defn normalize-ciphertext [text]
  (clojure.string/replace text #" " ""))