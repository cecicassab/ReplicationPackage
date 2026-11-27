(ns simple-cipher)

(defn rand-key
  "Returns a random key."
  []
  (apply str (repeatedly 100 #(char (+ (rand 26) 97)))))

(defn shift-char
  [c key-char]
  (let [base (if (Character/isUpperCase c) 65 97)
        shift (- (int key-char) base)]
    (char (+ base (mod (- (int c) base shift) 26)))))

(defn encode
  "Encodes text using the specified key."
  [key plaintext]
  (apply str (map shift-char plaintext (cycle key))))

(defn decode
  "Decodes text using the specified key."
  [key ciphertext]
  (apply str (map #(shift-char % (- (int (nth key (mod (int %) (count key)))) 97)) ciphertext (cycle key))))