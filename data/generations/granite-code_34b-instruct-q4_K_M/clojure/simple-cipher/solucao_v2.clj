(ns simple-cipher)

(defn rand-key
  "Returns a random key."
  []
  (apply str (repeatedly 100 #(char (+ (rand-int 26) 97)))))

(defn encode
  "Encodes text using the specified key."
  [key plaintext]
  (apply str (map #(char (+ (mod (+ %1 (int %2)) 26) 97)) (cycle key) plaintext)))

(defn decode
  "Decodes text using the specified key."
  [key ciphertext]
  (apply str (map #(char (- (mod (+ %1 (int %2)) 26) 97)) (cycle key) ciphertext)))