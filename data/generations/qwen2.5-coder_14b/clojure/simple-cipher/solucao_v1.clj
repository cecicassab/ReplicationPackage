(ns simple-cipher)

(defn rand-key
  "Returns a random key."
  []
  (apply str (repeatedly 100 #(char (+ (rand-int 26) 97)))))

(defn shift-char
  [char shift]
  (let [base (if (Character/isLowerCase char) 97 65)]
    (char (+ base (mod (- (int char) base shift) 26)))))

(defn encode
  "Encodes text using the specified key."
  [key plaintext]
  (let [key (cycle key)]
    (apply str (map (fn [p k] (shift-char p (- (int k) 97))) plaintext key))))

(defn decode
  "Decodes text using the specified key."
  [key ciphertext]
  (let [key (cycle key)]
    (apply str (map (fn [c k] (shift-char c (- 97 (- (int k) 97)))) ciphertext key))))