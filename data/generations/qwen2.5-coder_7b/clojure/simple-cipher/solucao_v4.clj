(ns simple-cipher)

(defn rand-key
  "Returns a random key."
  []
  (apply str (repeatedly 100 #(char (+ (rand 26) 97)))))

(defn encode
  "Encodes text using the specified key."
  [key plaintext]
  (let [key-length (count key)
        key-indices (cycle (map #(int (- % 97)) (seq key)))
        plaintext-indices (map #(int (- % 97)) (seq plaintext))]
    (apply str (map #(char (+ 97 (mod (+ %1 %2) 26))) key-indices plaintext-indices))))

(defn decode
  "Decodes text using the specified key."
  [key ciphertext]
  (let [key-length (count key)
        key-indices (cycle (map #(int (- % 97)) (seq key)))
        ciphertext-indices (map #(int (- % 97)) (seq ciphertext))]
    (apply str (map #(char (+ 97 (mod (- %1 %2) 26))) key-indices ciphertext-indices))))