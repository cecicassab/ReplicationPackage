(ns simple-cipher)

(defn rand-key
  "Returns a random key."
  []
  (apply str (repeatedly 100 #(char (+ (rand-int 26) 97)))))

(defn shift-char
  [char shift]
  (let [base (if (Character/isLowerCase char) 97 65)
        shifted (+ (- (int char) base) shift)]
    (char (+ base (mod shifted 26)))))

(defn vigenere-shift
  [key text]
  (let [key-indices (cycle (map #(- (int %) 97) key))]
    (map shift-char text key-indices)))

(defn encode
  "Encodes text using the specified key."
  [key plaintext]
  (apply str (vigenere-shift key plaintext)))

(defn decode
  "Decodes text using the specified key."
  [key ciphertext]
  (encode key ciphertext))