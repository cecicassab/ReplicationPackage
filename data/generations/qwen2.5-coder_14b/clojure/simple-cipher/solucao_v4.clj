(ns simple-cipher)

(defn rand-key
  "Returns a random key."
  []
  (apply str (repeatedly 100 #(char (+ (rand-int 26) 97)))))

(defn shift-char
  [char shift]
  (let [base (if (<= (int char) 122) 97 65)]
    (char (+ base (mod (- (int char) base shift) 26)))))

(defn vigenere-shift
  [key plaintext]
  (let [key-indices (cycle (map #(- (int %) 97) key))]
    (map (fn [c k] (shift-char c k)) plaintext key-indices)))

(defn encode
  "Encodes text using the specified key."
  [key plaintext]
  (apply str (vigenere-shift key plaintext)))

(defn decode
  "Decodes text using the specified key."
  [key ciphertext]
  (encode key ciphertext))