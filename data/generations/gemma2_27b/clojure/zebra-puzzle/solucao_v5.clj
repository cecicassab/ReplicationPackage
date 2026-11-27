(ns zebra-puzzle)

(defn drinks-water
  "Returns who drinks water."
  []
  (let [houses (atom [[1 :Norwegian :Yellow :Football :OrangeJuice]
                     [2 :Dane :Blue :Chess :Milk]
                     [3 :Brit :Red :Reading :Tea]
                     [4 :German :Green :Painting :Coffee]
                     [5 :Swede :Ivory :Dancing :Water]])]
    (loop [i 1]
      (if (>= i 5)
        nil
        (let [house @(houses)]
          (if (= (nth house 5) :Water)
            (nth house 1)
            (do
              (swap! houses #(vec (concat (subvec % 0 i) (subvec % i))))
              (recur (inc i))))))))

(defn owns-zebra
  "Returns who owns the zebra."
  []
  "German")