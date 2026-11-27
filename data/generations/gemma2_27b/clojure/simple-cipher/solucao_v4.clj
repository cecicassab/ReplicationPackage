(ns simple-cipher)

(defn rand-key
  "Returns a random key."
  []
  (apply str (repeatedly 100 #(char (+ 97 (rand 26))))))

(defn encode
  "Encodes text using the specified key."
  [key plaintext]
  (let [key (cycle key)
        shift #(mod (- (int %) 97) 26)]
    (apply str (map #(char (+ (int %) (shift (first key)))) plaintext))))

(defn decode
  "Decodes text using the specified key."
  [key ciphertext]
  (let [key (cycle key)
        shift #(mod (- (int %) 97) 26)]
    (apply str (map #(char (- (int %) (shift (first key)))) ciphertext))))