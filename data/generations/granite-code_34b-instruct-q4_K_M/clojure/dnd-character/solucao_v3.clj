(ns dnd-character)

(defn score-modifier
  "Calculates the modifier of the given score."
  [score]
  (quot (- score 10) 2))

(defn rand-ability
  "Generates a random ability."
  []
  (->> (repeatedly 4 (partial rand-int 6))
       (sort >)
       (take 3)
       (apply +)))

(defn rand-character
  "Generates a random character."
  []
  (let [abilities (repeatedly 6 rand-ability)]
    {:abilities abilities
     :constitution-modifier (score-modifier (get abilities 2))
     :hitpoints (+ 10 (score-modifier (get abilities 2)))}))