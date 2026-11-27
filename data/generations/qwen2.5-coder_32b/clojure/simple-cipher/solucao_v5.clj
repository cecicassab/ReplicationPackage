(ns simple-cipher)

(defn rand-key
  "Returns a random key."
  []
  (apply str (repeatedly 100 #(char (+ 97 (rand-int 26)))))

(defn encode
  "Encodes text using the specified key."
  [key plaintext]
  (let [key-seq (cycle key)
        shift-fn (fn [char key-char]
                   (let [shift (- (int key-char) 97)
                         new-char (char (+ 97 (mod (+ (- (int char) 97) shift) 26)))]
                     new-char))]
    (apply str (map shift-fn plaintext key-seq))))

(defn decode
  "Decodes text using the specified key."
  [key ciphertext]
  (let [key-seq (cycle key)
        shift-fn (fn [char key-char]
                   (let [shift (- (int key-char) 97)
                         new-char (char (+ 97 (mod (+ (- (int char) 97) (- 26 shift)) 26)))]
                     new-char))]
    (apply str (map shift-fn ciphertext key-seq))))