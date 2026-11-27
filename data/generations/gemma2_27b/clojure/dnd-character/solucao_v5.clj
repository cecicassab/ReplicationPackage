(defn score-modifier
  "Calculates the modifier of the given score."
  [score]
  (quot (- score 10) 2))

(defn rand-ability
  "Generates a random ability."
  []
  (let [rolls (repeatedly 4 #(rand-int 6))
        sorted-rolls (sort rolls)
        highest-three (take-last 3 sorted-rolls)]
    (apply + highest-three)))

(defn rand-character
  "Generates a random character."
  []
  (let [abilities (vec (repeatedly 6 rand-ability))
        constitution (nth abilities 2)
        con-modifier (score-modifier constitution)
        hitpoints (+ 10 con-modifier)]
    {:strength (nth abilities 0)
     :dexterity (nth abilities 1)
     :constitution constitution
     :intelligence (nth abilities 3)
     :wisdom (nth abilities 4)
     :charisma (nth abilities 5)
     :hitpoints hitpoints}))