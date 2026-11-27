(ns simple-cipher)

(defn rand-key
  "Returns a random key."
  []
  (apply str (repeatedly 100 (fn [] (char (+ (int \a) (rand-int 26)))))))

(defn encode
  "Encodes text using the specified key."
  [key plaintext]
  (let [shifts (map (fn [c] (- (int c) (int \a))) key)
        key-len (count shifts)]
    (apply str
          (map (fn [i c]
                 (if (and (<= (int \a) (int c)) (<= (int c) (int \z)))
                   (let [shift (nth shifts (mod i key-len))]
                     (char (+ (int \a) (mod (+ (- (int c) (int \a)) shift) 26))))
                   c))
               (range) plaintext))))

(defn decode
  "Decodes text using the specified key."
  [key ciphertext]
  (let [shifts (map (fn [c] (- (int c) (int \a))) key)
        key-len (count shifts)]
    (apply str
          (map (fn [i c]
                 (if (and (<= (int \a) (int c)) (<= (int c) (int \z)))
                   (let [shift (nth shifts (mod i key-len))]
                     (char (+ (int \a) (mod (- (- (int c) (int \a)) shift) 26))))
                   c))
               (range) ciphertext))))