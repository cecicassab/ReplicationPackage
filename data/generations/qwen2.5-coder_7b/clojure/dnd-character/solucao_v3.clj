(ns dnd-character)

(defn score-modifier
  "Calculates the modifier of the given score."
  [score]
  (quot (- score 10) 2))

(defn rand-ability
  "Generates a random ability."
  []
  (reduce + (sort (take 3 (repeatedly #(rand-int 7))))))

(defn rand-character
  "Generates a random character."
  []
  (let [abilities (vec (repeatedly 6 rand-ability))
        constitution (nth abilities 2)
        hitpoints (+ 10 (score-modifier constitution))]
    {:strength (nth abilities 0)
     :dexterity (nth abilities 1)
     :constitution constitution
     :intelligence (nth abilities 3)
     :wisdom (nth abilities 4)
     :charisma (nth abilities 5)
     :hitpoints hitpoints}))