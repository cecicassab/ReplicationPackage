To solve this problem, we need to transform a given input string into a specific format by following a series of steps. The goal is to encode the string into a ciphertext by rearranging its characters into a grid and then reading them column-wise. Finally, the ciphertext is formatted into chunks for output.

### Approach
1. **Normalize the Input String**: Convert the input string to lowercase and remove all non-alphabetic characters.
2. **Determine Grid Dimensions**: Calculate the dimensions (rows and columns) of the grid such that the product of rows and columns is at least the length of the normalized string.
3. **Create the Grid**: Split the normalized string into rows of equal length, padding with spaces if necessary to fill the grid completely.
4. **Generate Ciphertext**: Read the characters column-wise from the grid to form the ciphertext.
5. **Format the Ciphertext**: Split the ciphertext into chunks of specified length and join them with spaces for the final output.

### Solution Code
```clojure
(defn normalize-plaintext [s]
  (-> s
      (clojure.string/lower-case)
      (clojure.string/replace #"[^a-z]" "")))

(defn square-size [s]
  (let [len (count s)
        r (Math/floor (Math/sqrt len))]
    (if (>= (* r r) len)
      [r r]
      (if (>= (* r (inc r)) len)
        [r (inc r)]
        [(inc r) (inc r)]))))

(defn plaintext-segments [s r c]
  (let [required-length (* r c)
        padded (if (< (count s) required-length)
                 (str s (apply str (repeat (- required-length (count s)) " ")))
                 s)]
    (loop [i 0, result []]
      (if (>= i (count padded))
        result
        (recur (+ i c) (conj result (subs padded i (+ i c))))))))

(defn ciphertext [segments r c]
  (apply str
        (for [j (range c)]
          (apply str (for [i (range r)] (get (segments i) j))))))

(defn normalize-ciphertext [s r c]
  (let [chunk-size