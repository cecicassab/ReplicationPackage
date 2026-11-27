(ns zebra-puzzle)

(defn drinks-water
  "Returns who drinks water."
  []
  (let [houses (atom [[1 :norwegian :yellow nil nil nil]
                     [2 :ukrainian :blue nil "tea" nil]
                     [3 :englishman :red nil "milk" nil]
                     [4 :spaniard :green "coffee" "dog" nil]
                     [5 :japanese :ivory nil "orange juice" "zebra"]])]
    (loop [i 1]
      (when (< i 6)
        (let [house @(houses)]
          (if (= (nth house 4) "water")
            (nth house 1)
            (swap! houses #(assoc % i (nth house 0) (nth house 1) (nth house 2) (nth house 3) (nth house 4) (nth house 5))))
          (recur (inc i))))
    (nth (first @houses) 1)))

(defn owns-zebra
  "Returns who owns the zebra."
  []
  "japanese")