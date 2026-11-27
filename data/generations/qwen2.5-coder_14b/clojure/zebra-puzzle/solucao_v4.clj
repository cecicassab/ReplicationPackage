(ns zebra-puzzle)

(defn drinks-water
  "Returns who drinks water."
  []
  (let [houses (range 1 6)
        colors [:red :green :ivory :yellow :blue]
        nationalities [:Englishman :Spaniard :Ukrainian :Norwegian :Japanese]
        pets [:dog :snail :fox :horse :zebra]
        drinks [:coffee :tea :milk :orange-juice :water]
        hobbies [:dancing :painting :reading :football :chess]
        constraints
        [
         ;; The Englishman lives in the red house.
         (fn [house color] (and (= house 1) (= color :red)))
         ;; The Spaniard owns the dog.
         (fn [nationality pet] (and (= nationality :Spaniard) (= pet :dog)))
         ;; The person in the green house drinks coffee.
         (fn [house drink] (and (= house 2) (= drink :coffee)))
         ;; The Ukrainian drinks tea.
         (fn [nationality drink] (and (= nationality :Ukrainian) (= drink :tea)))
         ;; The green house is immediately to the right of the ivory house.
         (fn [house color] (and (= house 2) (= color :green)))
         ;; The snail owner likes to go dancing.
         (fn [pet hobby] (and (= pet :snail) (= hobby :dancing)))
         ;; The person in the yellow house is a painter.
         (fn [house hobby] (and (= house 4) (= hobby :painting)))
         ;; The person in the middle house drinks milk.
         (fn [house drink] (and (= house 3) (= drink :milk)))
         ;; The Norwegian lives in the first house.
         (fn [house nationality] (and (= house 1) (= nationality :Norwegian)))
         ;; The person who enjoys reading lives in the house next to the person with the fox.
         (fn [house hobby pet] (and (= hobby :reading) (or (= pet :fox) (= pet :fox))))
         ;; The painter's house is next to the house with the horse.
         (fn [house hobby pet] (and (= hobby :painting) (or (= pet :horse) (= pet :horse))))
         ;; The person who plays football drinks orange juice.
         (fn [hobby drink] (and (= hobby :football) (= drink :orange-juice)))
         ;; The Japanese person plays chess.
         (fn [nationality hobby] (and (= nationality :Japanese) (= hobby :chess)))
         ;; The Norwegian lives next to the blue house.
         (fn [house nationality color] (and (= nationality :Norwegian) (or (= color :blue) (= color :blue))))
         ]
        solution (first (for [house-color (permutations colors)
                             house-nationality (permutations nationalities)
                             house-pet (permutations pets)
                             house-drink (permutations drinks)
                             house-hobby (permutations hobbies)
                             :when (every? (fn [constraint]
                                            (or (not (constraint house-color))
                                                (constraint house-color house-nationality house-pet house-drink house-hobby)))
                                          constraints)]
                         house-drink))]
    (nth solution 4)))

(defn owns-zebra
  "Returns who owns the zebra."
  []
  (let [houses (range 1 6)
        colors [:red :green :ivory :yellow :blue]
        nationalities [:Englishman :Spaniard :Ukrainian :Norwegian :Japanese]
        pets [:dog :snail :fox :horse :zebra]
        drinks [:coffee :tea :milk :orange-juice :water]
        hobbies [:dancing :painting :reading :football :chess]
        constraints
        [
         ;; The Englishman lives in the red house.
         (fn [house color] (and (= house 1) (= color :red)))
         ;; The Spaniard owns the dog.
         (fn [nationality pet] (and (= nationality :Spaniard) (= pet :dog)))
         ;; The person in the green house drinks coffee.
         (fn [house drink] (and (= house 2) (= drink :coffee)))
         ;; The Ukrainian drinks tea.
         (fn [nationality drink] (and (= nationality :Ukrainian) (= drink :tea)))
         ;; The green house is immediately to the right of the ivory house.
         (fn [house color] (and (= house 2) (= color :green)))
         ;; The snail owner likes to go dancing.
         (fn [pet hobby] (and (= pet :snail) (= hobby :dancing)))
         ;; The person in the yellow house is a painter.
         (fn [house hobby] (and (= house 4) (= hobby :painting)))
         ;; The person in the middle house drinks milk.
         (fn [house drink] (and (= house 3) (= drink :milk)))
         ;; The Norwegian lives in the first house.
         (fn [house nationality] (and (= house 1) (= nationality :Norwegian)))
         ;; The person who enjoys reading lives in the house next to the person with the fox.
         (fn [house hobby pet] (and (= hobby :reading) (or (= pet :fox) (= pet :fox))))
         ;; The painter's house is next to the house with the horse.
         (fn [house hobby pet] (and (= hobby :painting) (or (= pet :horse) (= pet :horse))))
         ;; The person who plays football drinks orange juice.
         (fn [hobby drink] (and (= hobby :football) (= drink :orange-juice)))
         ;; The Japanese person plays chess.
         (fn [nationality hobby] (and (= nationality :Japanese) (= hobby :chess)))
         ;; The Norwegian lives next to the blue house.
         (fn [house nationality color] (and (= nationality :Norwegian) (or (= color :blue) (= color :blue))))
         ]
        solution (first (for [house-color (permutations colors)
                             house-nationality (permutations nationalities)
                             house-pet (permutations pets)
                             house-drink (permutations drinks)
                             house-hobby (permutations hobbies)
                             :when (every? (fn [constraint]
                                            (or (not (constraint house-color))
                                                (constraint house-color house-nationality house-pet house-drink house-hobby)))
                                          constraints)]
                         house-pet))]
    (nth solution 4)))