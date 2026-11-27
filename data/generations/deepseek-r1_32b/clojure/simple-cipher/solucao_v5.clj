(ns simple-cipher)

(defn rand-key
  "Returns a random key."
  []
  (apply str (repeatedly 100 (fn [] (char (+ 97 (rand-int 26)))))))

(defn encode
  "Encodes text using the specified key."
  [key plaintext]
  (let [key-seq (cycle key)
        key-chars (map char key-seq)
        plaintext-chars (seq plaintext)]
    (apply str (map (fn [p k]
                      (let [p-code (- (int p) 97)
                            k-code (- (int k) 97)
                            c-code (mod (+ p-code k-code) 26)]
                        (char (+ c-code 97))))
                    plaintext-chars
                    (take (count plaintext) key-chars))))))

(defn decode
  "Decodes text using the specified key."
  [key ciphertext]
  (let [key-seq (cycle key)
        key-chars (map char key-seq)
        ciphertext-chars (seq ciphertext)]
    (apply str (map (fn [c k]
                      (let [c-code (- (int c) 97)
                            k-code (- (int k) 97)
                            p-code (mod (- c-code k-code) 26)]
                        (char (+ p-code 97))))
                    ciphertext-chars
                    (take (count ciphertext) key-chars))))))