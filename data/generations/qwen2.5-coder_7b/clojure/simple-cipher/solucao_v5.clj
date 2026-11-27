(ns simple-cipher)

(defn rand-key
  "Returns a random key."
  []
  (let [alphabet (mapv char (range 97 123))
        key-length 100]
    (apply str (repeatedly key-length #(rand-nth alphabet)))))

(defn shift-char
  [char shift]
  (let [base (if (Character/isUpperCase char) 65 97)
        shifted (+ (- (int char) base) shift)]
    (char (+ base (mod shifted 26)))))

(defn encode
  "Encodes text using the specified key."
  [key plaintext]
  (let [key-length (count key)
        shifted-plaintext (map-indexed (fn [i char]
                                        (shift-char char (int (key (mod i key-length)) -97)))
                                      plaintext)]
    (apply str shifted-plaintext)))

(defn decode
  "Decodes text using the specified key."
  [key ciphertext]
  (let [key-length (count key)
        shifted-ciphertext (map-indexed (fn [i char]
                                          (shift-char char (- (int (key (mod i key-length)) -97))))
                                      ciphertext)]
    (apply str shifted-ciphertext)))