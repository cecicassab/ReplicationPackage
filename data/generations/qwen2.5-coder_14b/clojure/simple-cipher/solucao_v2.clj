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

(defn encode
  "Encodes text using the specified key."
  [key plaintext]
  (let [shifts (map #(- (int %) 97) (cycle key))]
    (apply str (map shift-char plaintext shifts))))

(defn decode
  "Decodes text using the specified key."
  [key ciphertext]
  (let [shifts (map #(- (int %) 97) (cycle key))]
    (apply str (map #(shift-char % (- 26 %2)) ciphertext shifts))))