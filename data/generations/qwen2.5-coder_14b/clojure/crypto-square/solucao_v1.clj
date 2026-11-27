(ns crypto-square)

(defn normalize-plaintext [text]
  (-> text
      (clojure.string/lower-case)
      (clojure.string/replace #"[^a-z0-9]" "")))

(defn square-size [text]
  (let [length (count text)
        sqrt (Math/sqrt length)]
    (let [r (int (Math/floor sqrt))
          c (int (Math/ceil sqrt))]
      (if (and (>= (* r c) length) (>= c r) (<= (- c r) 1))
        [r c]
        (recur text)))))

(defn plaintext-segments [text]
  (let [[r c] (square-size text)
        normalized (normalize-plaintext text)]
    (for [i (range r)]
      (subs normalized (* i c) (min (* (inc i) c) (count normalized))))))

(defn ciphertext [text]
  (let [[r c] (square-size text)
        segments (plaintext-segments text)]
    (apply str (for [j (range c)]
                 (apply str (for [i (range r)]
                              (nth (nth segments i) j "")))))))

(defn normalize-ciphertext [text]
  (clojure.string/join " " (re-seq #".{1,7}" (ciphertext text))))