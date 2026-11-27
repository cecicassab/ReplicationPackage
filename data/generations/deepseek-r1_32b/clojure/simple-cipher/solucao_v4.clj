(ns simple-cipher)

(defn rand-key
  "Returns a random key."
  []
  (apply str (map (fn [] (char (+ (int (rand 26)) 97))) (range 100))))

(defn encode
  "Encodes text using the specified key."
  [key plaintext]
  (let [n (count plaintext)
        key-stream (take n (cycle key))]
    (apply str (map (fn [p k]
                      (if (and (<= (int p) 122) (>= (int p) 97))
                        (let [p-code (- (int p) 97)
                              k-shift (- (int k) 97)]
                          (char (+ (mod (+ p-code k-shift) 26) 97)))
                        p))
                    plaintext key-stream))))

(defn decode
  "Decodes text using the specified key."
  [key ciphertext]
  (let [n (count ciphertext)
        key-stream (take n (cycle key))]
    (apply str (map (fn [c k]
                      (if (and (<= (int c) 122) (>= (int c) 97))
                        (let [c-code (- (int c) 97)
                              k-shift (- (int k) 97)]
                          (char (+ (mod (- c-code k-shift) 26) 97)))
                        c))
                    ciphertext key-stream))))