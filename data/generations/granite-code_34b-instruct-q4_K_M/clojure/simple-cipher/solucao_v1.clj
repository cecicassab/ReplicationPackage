(ns simple-cipher)

(defn rand-key
  "Returns a random key."
  []
  (apply str (repeatedly 100 #(char (+ (rand-int 26) 97)))))

(defn encode
  "Encodes text using the specified key."
  [key plaintext]
  (let [key-length (count key)]
    (apply str (map #(char (+ %1 %2))
                    (map #(int (mod (int %) 97)) plaintext)
                    (map #(int (mod (int %) 97)) (cycle key))))))

(defn decode
  "Decodes text using the specified key."
  [key ciphertext]
  (let [key-length (count key)]
    (apply str (map #(char (- %1 %2))
                    (map #(int (mod (int %) 97)) ciphertext)
                    (map #(int (mod (int %) 97)) (cycle key))))))