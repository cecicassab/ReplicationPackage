(ns simple-cipher)

(defn rand-key
  "Returns a random key."
  []
  (apply str (repeatedly 100 (fn [] (char (+ 97 (rand-int 26)))))))

(defn encode
  "Encodes text using the specified key."
  [key plaintext]
  (let [key (clojure.string/lower-case key)
        shifts (map #(- (int %) 97) key)
        key-length (count shifts)
        plaintext-chars (seq plaintext)]
    (apply str
          (map-indexed
           (fn [i c]
             (if (Character/isLowerCase c)
               (let [shift (nth shifts (mod i key-length))]
                 (char (+ 97 (mod (+ (- (int c) 97) shift) 26))))
               c))
           plaintext-chars))))

(defn decode
  "Decodes text using the specified key."
  [key ciphertext]
  (let [key (clojure.string/lower-case key)
        shifts (map #(- (int %) 97) key)
        key-length (count shifts)
        ciphertext-chars (seq ciphertext)]
    (apply str
          (map-indexed
           (fn [i c]
             (if (Character/isLowerCase c)
               (let [shift (nth shifts (mod i key-length))]
                 (char (+ 97 (mod (- (- (int c) 97) shift) 26))))
               c))
           ciphertext-chars))))