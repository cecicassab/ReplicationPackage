(ns dnd-character)

(defn score-modifier
  "Calculates the modifier of the given score."
  [score]
  (quot (- score 10) 2))

(defn rand-ability
  "Generates a random ability."
  []
  (let [rolls (repeatedly 4 #(rand-int 6))
        sorted-rolls (sort rolls)
        ability-score (reduce + (drop-last sorted-rolls))]
    ability-score))

(defn rand-character
  "Generates a random character."
  []
  (let [abilities (map rand-ability (range 6))
        constitution (nth abilities 2)
        hitpoints (+ 10 (score-modifier constitution))]
    {:strength (nth abilities 0)
     :dexterity (nth abilities 1)
     :constitution constitution
     :intelligence (nth abilities 3)
     :wisdom (nth abilities 4)
     :charisma (nth abilities 5)
     :hitpoints hitpoints}))