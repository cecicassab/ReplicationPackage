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
                               (and (= (nth house 0) "red") (= (nth house 1) "Englishman") (= (nth house 2) "dog") (= (nth house 3) "coffee") (= (nth house 4) "tea") (= (nth house 5) "milk") (= (nth house 6) "dancing") (= (nth house 7) "painting") (= (nth house 8) "milk") (= (nth house 9) "Norwegian") (= (nth house 10) "reading") (= (nth house 11) "painting") (= (nth house 12) "horse") (= (nth house 13) "orange juice") (= (nth house 14) "chess") (= (nth house 15) "blue")))
                             houses))))]
    (nth (solve) 4)))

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
                               (and (= (nth house 0) "red") (= (nth house 1) "Englishman") (= (nth house 2) "dog") (= (nth house 3) "coffee") (= (nth house 4) "tea") (= (nth house 5) "milk") (= (nth house 6) "dancing") (= (nth house 7) "painting") (= (nth house 8) "milk") (= (nth house 9) "Norwegian") (= (nth house 10) "reading") (= (nth house 11) "painting") (= (nth house 12) "horse") (= (nth house 13) "orange juice") (= (nth house 14) "chess") (= (nth house 15) "blue")))
                             houses))))]
    (nth (solve) 2)))