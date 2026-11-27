(ns zebra-puzzle)

(defn drinks-water
  "Returns who drinks water."
  []
  (let [houses (range 1 6)
        colors [:red :green :ivory :yellow :blue]
        nationalities [:englishman :spaniard :ukrainian :norwegian :japanese]
        pets [:dog :snails :fox :horse :zebra]
        drinks [:coffee :tea :milk :orange-juice :water]
        hobbies [:dancing :painter :reading :football :chess]
        permutations (for [c (clojure.math.combinatorics/permutations colors)
                           n (clojure.math.combinatorics/permutations nationalities)
                           p (clojure.math.combinatorics/permutations pets)
                           d (clojure.math.combinatorics/permutations drinks)
                           h (clojure.math.combinatorics/permutations hobbies)]
                       (zipmap houses (map vector c n p d h)))]
    (first (for [perm permutations
                 :let [englishman-house (first (filter #(= :englishman (second %)) perm))
                       spaniard-house (first (filter #(= :spaniard (second %)) perm))
                       dog-house (first (filter #(= :dog (nth % 2)) perm))
                       green-house (first (filter #(= :green (first %)) perm))
                       ivory-house (first (filter #(= :ivory (first %)) perm))
                       coffee-house (first (filter #(= :coffee (nth % 3)) perm))
                       ukrainian-house (first (filter #(= :ukrainian (second %)) perm))
                       tea-house (first (filter #(= :tea (nth % 3)) perm))
                       yellow-house (first (filter #(= :yellow (first %)) perm))
                       painter-house (first (filter #(= :painter (nth % 4)) perm))
                       middle-house 3
                       milk-house middle-house
                       norwegian-house (first (filter #(= :norwegian (second %)) perm))
                       reading-house (first (filter #(= :reading (nth % 4)) perm))
                       fox-house (first (filter #(= :fox (nth % 2)) perm))
                       horse-house (first (filter #(= :horse (nth % 2)) perm))
                       football-house (first (filter #(= :football (nth % 4)) perm))
                       orange-juice-house (first (filter #(= :orange-juice (nth % 3)) perm))
                       japanese-house (first (filter #(= :japanese (second %)) perm))
                       chess-house (first (filter #(= :chess (nth % 4)) perm))
                       blue-house (first (filter #(= :blue (first %)) perm))]
                 :when (and (= englishman-house red-house)
                            (= spaniard-house dog-house)
                            (= green-house (inc ivory-house))
                            (= coffee-house green-house)
                            (= ukrainian-house tea-house)
                            (= yellow-house painter-house)
                            (= milk-house middle-house)
                            (= norwegian-house 1)
                            (or (= (dec reading-house) fox-house) (= (inc reading-house) fox-house))
                            (or (= (dec painter-house) horse-house) (= (inc painter-house) horse-house))
                            (= football-house orange-juice-house)
                            (= japanese-house chess-house)
                            (or (= (dec norwegian-house) blue-house) (= (inc norwegian-house) blue-house)))]
             (first (filter #(= :water (nth % 3)) (perm))))))

(defn owns-zebra
  "Returns who owns the zebra."
  []
  (let [houses (range 1 6)
        colors [:red :green :ivory :yellow :blue]
        nationalities [:englishman :spaniard :ukrainian :norwegian :japanese]
        pets [:dog :snails :fox :horse :zebra]
        drinks [:coffee :tea :milk :orange-juice :water]
        hobbies [:dancing :painter :reading :football :chess]
        permutations (for [c (clojure.math.combinatorics/permutations colors)
                           n (clojure.math.combinatorics/permutations nationalities)
                           p (clojure.math.combinatorics/permutations pets)
                           d (clojure.math.combinatorics/permutations drinks)
                           h (clojure.math.combinatorics/permutations hobbies)]
                       (zipmap houses (map vector c n p d h)))]
    (first (for [perm permutations
                 :let [englishman-house (first (filter #(= :englishman (second %)) perm))
                       spaniard-house (first (filter #(= :spaniard (second %)) perm))
                       dog-house (first (filter #(= :dog (nth % 2)) perm))
                       green-house (first (filter #(= :green (first %)) perm))
                       ivory-house (first (filter #(= :ivory (first %)) perm))
                       coffee-house (first (filter #(= :coffee (nth % 3)) perm))
                       ukrainian-house (first (filter #(= :ukrainian (second %)) perm))
                       tea-house (first (filter #(= :tea (nth % 3)) perm))
                       yellow-house (first (filter #(= :yellow (first %)) perm))
                       painter-house (first (filter #(= :painter (nth % 4)) perm))
                       middle-house 3
                       milk-house middle-house
                       norwegian-house (first (filter #(= :norwegian (second %)) perm))
                       reading-house (first (filter #(= :reading (nth % 4)) perm))
                       fox-house (first (filter #(= :fox (nth % 2)) perm))
                       horse-house (first (filter #(= :horse (nth % 2)) perm))
                       football-house (first (filter #(= :football (nth % 4)) perm))
                       orange-juice-house (first (filter #(= :orange-juice (nth % 3)) perm))
                       japanese-house (first (filter #(= :japanese (second %)) perm))
                       chess-house (first (filter #(= :chess (nth % 4)) perm))
                       blue-house (first (filter #(= :blue (first %)) perm))]
                 :when (and (= englishman-house red-house)
                            (= spaniard-house dog-house)
                            (= green-house (inc ivory-house))
                            (= coffee-house green-house)
                            (= ukrainian-house tea-house)
                            (= yellow-house painter-house)
                            (= milk-house middle-house)
                            (= norwegian-house 1)
                            (or (= (dec reading-house) fox-house) (= (inc reading-house) fox-house))
                            (or (= (dec painter-house) horse-house) (= (inc painter-house) horse-house))
                            (= football-house orange-juice-house)
                            (= japanese-house chess-house)
                            (or (= (dec norwegian-house) blue-house) (= (inc norwegian-house) blue-house)))]
             (second (first (filter #(= :zebra (nth % 2)) (perm)))))))