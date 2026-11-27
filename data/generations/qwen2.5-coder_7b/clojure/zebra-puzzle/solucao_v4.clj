(ns zebra-puzzle)

(defn drinks-water
  "Returns who drinks water."
  []
  (letfn [(solve []
            (let [colors ["red" "green" "ivory" "yellow" "blue"]
                  nationalities ["Englishman" "Spaniard" "Ukrainian" "Norwegian" "Japanese"]
                  pets ["dog" "snail" "fox" "horse" "zebra"]
                  drinks ["coffee" "tea" "milk" "orange juice" "water"]
                  hobbies ["dancing" "painting" "reading" "football" "chess"]
                  houses (map vector colors nationalities pets drinks hobbies)]
              (first (filter (fn [house]
                               (and (= (nth house 0) "green") (= (nth house 3) "coffee")))
                             houses)))))
    (solve)))

(defn owns-zebra
  "Returns who owns the zebra."
  []
  (letfn [(solve []
            (let [colors ["red" "green" "ivory" "yellow" "blue"]
                  nationalities ["Englishman" "Spaniard" "Ukrainian" "Norwegian" "Japanese"]
                  pets ["dog" "snail" "fox" "horse" "zebra"]
                  drinks ["coffee" "tea" "milk" "orange juice" "water"]
                  hobbies ["dancing" "painting" "reading" "football" "chess"]
                  houses (map vector colors nationalities pets drinks hobbies)]
              (first (filter (fn [house]
                               (and (= (nth house 2) "zebra") (= (nth house 0) "green")))
                             houses)))))
    (solve)))