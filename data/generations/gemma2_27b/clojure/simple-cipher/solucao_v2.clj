(ns simple-cipher)

(defn rand-key
  "Returns a random key."
  []
  (apply str (repeatedly 100 #(char (+ (rand 26) 97)))))

(defn encode
  "Encodes text using the specified key."
  [key plaintext]
  (let [key (cycle key)
        shift #(mod (- (int %) 97) 26)]
    (apply str (map #(char (+ (shift (int %)) (shift (first (next key))))) plaintext))))

(defn decode
  "Decodes text using the specified key."
  [key ciphertext]
  (let [key (cycle key)
        shift #(mod (- (int %) 97) 26)]
    (apply str (map #(char (mod (+ (int %) (- (shift (first (next key))))) 26) 97)) ciphertext))))