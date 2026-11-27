(ns simple-cipher)

(defn rand-key
  "Returns a random key."
  []
  (apply str (repeatedly 100 #(char (+ (rand-int 26) 97)))))

(defn encode
  "Encodes text using the specified key."
  [key plaintext]
  (let [key-length (count key)
        key (apply str (cycle key))]
    (apply str (map #(char (+ %1 %2 97))
                    (map #(int %) plaintext)
                    (map #(int %) key)))))

(defn decode
  "Decodes text using the specified key."
  [key ciphertext]
  (let [key-length (count key)
        key (apply str (cycle key))]
    (apply str (map #(char (- %1 %2 97))
                    (map #(int %) ciphertext)
                    (map #(int %) key)))))