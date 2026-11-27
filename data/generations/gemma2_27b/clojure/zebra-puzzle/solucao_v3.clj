(ns zebra-puzzle)

(defn drinks-water
  "Returns who drinks water."
  []
  (let [houses (atom [[1 :norwegian :yellow :football :orange-juice]
                     [2 :ukrainian :blue :reading :tea]
                     [3 :englishman :red :dancing :milk]
                     [4 :spaniard :green :chess :coffee]
                     [5 :japanese :ivory :painting :water]])]
    (loop [i 1]
      (if (= i 6)
        (first (filter #(= (:drink %) :water) @houses))
        (do
          (swap! houses #(map #(if (= (:house %) i)
                               (assoc % :drink :water)
                               %) %))
          (recur (inc i)))))))

(defn owns-zebra
  "Returns who owns the zebra."
  []
  (let [houses (atom [[1 :norwegian :yellow :football :orange-juice]
                     [2 :ukrainian :blue :reading :tea]
                     [3 :englishman :red :dancing :milk]
                     [4 :spaniard :green :chess :coffee]
                     [5 :japanese :ivory :painting :water]])]
    (loop [i 1]
      (if (= i 6)
        (first (filter #(= (:pet %) :zebra) @houses))
        (do
          (swap! houses #(map #(if (= (:house %) i)
                               (assoc % :pet :zebra)
                               %) %))
          (recur (inc i)))))))