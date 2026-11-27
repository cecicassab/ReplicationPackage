(ns crypto-square)

(defn normalize-plaintext [text]
  (->> text
       (clojure.string/replace #"[^a-z]" "")
       (clojure.string/lower-case)))

(defn square-size [text]
  (let [n (count (normalize-plaintext text))]
    (loop [r 1]
      (if (and (>= (* r r) n)
               (>= r (/ n r))
               (<= (- (inc r) r) 1))
        r
        (recur (inc r))))))

(defn plaintext-segments [text]
  (let [n (count (normalize-plaintext text))
        r (square-size text)]
    (partition r (str/join (take n (cycle (normalize-plaintext text)))))))

(defn ciphertext [text]
  (apply str (interpose " " (map #(apply str %) (plaintext-segments text)))))

(defn normalize-ciphertext [text]
  (clojure.string/replace (ciphertext text) #" " ""))