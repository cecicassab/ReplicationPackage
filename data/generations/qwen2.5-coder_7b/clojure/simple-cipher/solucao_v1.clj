(ns simple-cipher)

(defn rand-key
  "Returns a random key."
  []
  (apply str (repeatedly 100 #(char (+ (rand 26) 97)))))

(defn shift-char
  [c shift]
  (let [base (if (Character/isUpperCase c) 65 97)]
    (char (+ base (mod (+ (- (int c) base) shift) 26)))))

(defn encode
  "Encodes text using the specified key."
  [key plaintext]
  (let [key-length (count key)
        key-stream (cycle (map #(Character/getNumericValue %) key))]
    (apply str (map shift-char plaintext key-stream))))

(defn decode
  "Decodes text using the specified key."
  [key ciphertext]
  (let [key-length (count key)
        key-stream (cycle (map #(Character/getNumericValue %) key))]
    (apply str (map #(shift-char % (- %2)) ciphertext key-stream))))