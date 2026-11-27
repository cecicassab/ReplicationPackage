(ns simple-cipher)

(defn rand-key
  "Returns a random key."
  []
  (apply str (repeatedly 100 #(char (+ (rand 26) 97)))))

(defn shift-char
  "Shifts a character by a given distance, wrapping around the alphabet."
  [c distance]
  (let [base (if (Character/isUpperCase c) 65 97)]
    (char (+ base (mod (+ (- (int c) base) distance) 26)))))

(defn encode
  "Encodes text using the specified key."
  [key plaintext]
  (let [key-length (count key)
        key-seq (cycle (map #(Character/getNumericValue %) (map int key)))
        shifted-plaintext (map (fn [c d] (shift-char c d)) plaintext key-seq)]
    (apply str shifted-plaintext)))

(defn decode
  "Decodes text using the specified key."
  [key ciphertext]
  (let [key-length (count key)
        key-seq (cycle (map #(Character/getNumericValue %) (map int key)))
        shifted-ciphertext (map (fn [c d] (shift-char c (- d))) ciphertext key-seq)]
    (apply str shifted-ciphertext)))