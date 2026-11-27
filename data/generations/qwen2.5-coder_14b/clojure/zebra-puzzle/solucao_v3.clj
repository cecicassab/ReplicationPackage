(ns zebra-puzzle)

(defn drinks-water
  "Returns who drinks water."
  []
  (let [houses (range 1 6)
        constraints
        (fn [solution]
          (and
           ;; 1. There are five houses.
           (= (count solution) 5)
           ;; 2. The Englishman lives in the red house.
           (= (:nationality (nth solution 2)) "Englishman")
           ;; 3. The Spaniard owns the dog.
           (= (:pet (nth solution 3)) "dog")
           ;; 4. The person in the green house drinks coffee.
           (= (:drink (nth solution 2)) "coffee")
           ;; 5. The Ukrainian drinks tea.
           (= (:drink (nth solution 4)) "tea")
           ;; 6. The green house is immediately to the right of the ivory house.
           (= (:color (nth solution 2)) "green")
           (= (:color (nth solution 1)) "ivory")
           ;; 7. The snail owner likes to go dancing.
           (= (:hobby (nth solution 0)) "dancing")
           ;; 8. The person in the yellow house is a painter.
           (= (:hobby (nth solution 3)) "painting")
           ;; 9. The person in the middle house drinks milk.
           (= (:drink (nth solution 2)) "milk")
           ;; 10. The Norwegian lives in the first house.
           (= (:nationality (nth solution 0)) "Norwegian")
           ;; 11. The person who enjoys reading lives in the house next to the person with the fox.
           (or
            (= (:hobby (nth solution 0)) "reading")
            (= (:hobby (nth solution 1)) "reading")
            (= (:hobby (nth solution 2)) "reading")
            (= (:hobby (nth solution 3)) "reading")
            (= (:hobby (nth solution 4)) "reading"))
           (or
            (= (:pet (nth solution 0)) "fox")
            (= (:pet (nth solution 1)) "fox")
            (= (:pet (nth solution 2)) "fox")
            (= (:pet (nth solution 3)) "fox")
            (= (:pet (nth solution 4)) "fox"))
           ;; 12. The painter's house is next to the house with the horse.
           (or
            (= (:hobby (nth solution 0)) "painting")
            (= (:hobby (nth solution 1)) "painting")
            (= (:hobby (nth solution 2)) "painting")
            (= (:hobby (nth solution 3)) "painting")
            (= (:hobby (nth solution 4)) "painting"))
           (or
            (= (:pet (nth solution 0)) "horse")
            (= (:pet (nth solution 1)) "horse")
            (= (:pet (nth solution 2)) "horse")
            (= (:pet (nth solution 3)) "horse")
            (= (:pet (nth solution 4)) "horse"))
           ;; 13. The person who plays football drinks orange juice.
           (= (:drink (nth solution 3)) "orange juice")
           ;; 14. The Japanese person plays chess.
           (= (:hobby (nth solution 4)) "chess")
           ;; 15. The Norwegian lives next to the blue house.
           (or
            (= (:nationality (nth solution 0)) "Norwegian")
            (= (:nationality (nth solution 1)) "Norwegian")
            (= (:nationality (nth solution 2)) "Norwegian")
            (= (:nationality (nth solution 3)) "Norwegian")
            (= (:nationality (nth solution 4)) "Norwegian"))
           (or
            (= (:color (nth solution 0)) "blue")
            (= (:color (nth solution 1)) "blue")
            (= (:color (nth solution 2)) "blue")
            (= (:color (nth solution 3)) "blue")
            (= (:color (nth solution 4)) "blue"))))]
    (let [nationalities ["Norwegian" "Englishman" "Spaniard" "Ukrainian" "Japanese"]
          colors ["red" "green" "ivory" "yellow" "blue"]
          pets ["dog" "snail" "fox" "horse" "zebra"]
          drinks ["coffee" "tea" "milk" "orange juice" "water"]
          hobbies ["dancing" "painting" "reading" "chess" "football"]
          all-permutations
          (for [nationality nationalities
                color colors
                pet pets
                drink drinks
                hobby hobbies]
            {:nationality nationality
             :color color
             :pet pet
             :drink drink
             :hobby hobby})]
      (let [valid-solutions (filter constraints all-permutations)]
        (let [water-drinker (first (filter #(= (:drink %) "water") valid-solutions))]
          (:nationality water-drinker)))))

(defn owns-zebra
  "Returns who owns the zebra."
  []
  (let [houses (range 1 6)
        constraints
        (fn [solution]
          (and
           ;; 1. There are five houses.
           (= (count solution) 5)
           ;; 2. The Englishman lives in the red house.
           (= (:nationality (nth solution 2)) "Englishman")
           ;; 3. The Spaniard owns the dog.
           (= (:pet (nth solution 3)) "dog")
           ;; 4. The person in the green house drinks coffee.
           (= (:drink (nth solution 2)) "coffee")
           ;; 5. The Ukrainian drinks tea.
           (= (:drink (nth solution 4)) "tea")
           ;; 6. The green house is immediately to the right of the ivory house.
           (= (:color (nth solution 2)) "green")
           (= (:color (nth solution 1)) "ivory")
           ;; 7. The snail owner likes to go dancing.
           (= (:hobby (nth solution 0)) "dancing")
           ;; 8. The person in the yellow house is a painter.
           (= (:hobby (nth solution 3)) "painting")
           ;; 9. The person in the middle house drinks milk.
           (= (:drink (nth solution 2)) "milk")
           ;; 10. The Norwegian lives in the first house.
           (= (:nationality (nth solution 0)) "Norwegian")
           ;; 11. The person who enjoys reading lives in the house next to the person with the fox.
           (or
            (= (:hobby (nth solution 0)) "reading")
            (= (:hobby (nth solution 1)) "reading")
            (= (:hobby (nth solution 2)) "reading")
            (= (:hobby (nth solution 3)) "reading")
            (= (:hobby (nth solution 4)) "reading"))
           (or
            (= (:pet (nth solution 0)) "fox")
            (= (:pet (nth solution 1)) "fox")
            (= (:pet (nth solution 2)) "fox")
            (= (:pet (nth solution 3)) "fox")
            (= (:pet (nth solution 4)) "fox"))
           ;; 12. The painter's house is next to the house with the horse.
           (or
            (= (:hobby (nth solution 0)) "painting")
            (= (:hobby (nth solution 1)) "painting")
            (= (:hobby (nth solution 2)) "painting")
            (= (:hobby (nth solution 3)) "painting")
            (= (:hobby (nth solution 4)) "painting"))
           (or
            (= (:pet (nth solution 0)) "horse")
            (= (:pet (nth solution 1)) "horse")
            (= (:pet (nth solution 2)) "horse")
            (= (:pet (nth solution 3)) "horse")
            (= (:pet (nth solution 4)) "horse"))
           ;; 13. The person who plays football drinks orange juice.
           (= (:drink (nth solution 3)) "orange juice")
           ;; 14. The Japanese person plays chess.
           (= (:hobby (nth solution 4)) "chess")
           ;; 15. The Norwegian lives next to the blue house.
           (or
            (= (:nationality (nth solution 0)) "Norwegian")
            (= (:nationality (nth solution 1)) "Norwegian")
            (= (:nationality (nth solution 2)) "Norwegian")
            (= (:nationality (nth solution 3)) "Norwegian")
            (= (:nationality (nth solution 4)) "Norwegian"))
           (or
            (= (:color (nth solution 0)) "blue")
            (= (:color (nth solution 1)) "blue")
            (= (:color (nth solution 2)) "blue")
            (= (:color (nth solution 3)) "blue")
            (= (:color (nth solution 4)) "blue"))))]
    (let [nationalities ["Norwegian" "Englishman" "Spaniard" "Ukrainian" "Japanese"]
          colors ["red" "green" "ivory" "yellow" "blue"]
          pets ["dog" "snail" "fox" "horse" "zebra"]
          drinks ["coffee" "tea" "milk" "orange juice" "water"]
          hobbies ["dancing" "painting" "reading" "chess" "football"]
          all-permutations
          (for [nationality nationalities
                color colors
                pet pets
                drink drinks
                hobby hobbies]
            {:nationality nationality
             :color color
             :pet pet
             :drink drink
             :hobby hobby})]
      (let [valid-solutions (filter constraints all-permutations)]
        (let [zebra-owner (first (filter #(= (:pet %) "zebra") valid-solutions))]
          (:nationality zebra-owner))))))