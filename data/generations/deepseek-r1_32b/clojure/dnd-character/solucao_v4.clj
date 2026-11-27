(ns dnd-character)

(defn score-modifier
  "Calculates the modifier of the given score."
  [score]
  (int (Math/floor (/ (score - 10) 2))))

(defn rand-ability
  "Generates a random ability."
  []
  (let [rolls (take 4 (repeatedly (fn [] (inc (rand-int 6))))]
    (apply + (drop 1 (sort rolls)))))

(defn rand-character
  "Generates a random character."
  []
  (let [strength (rand-ability)
        dexterity (rand-ability)
        constitution (rand-ability)
        intelligence (rand-ability)
        wisdom (rand-ability)
        charisma (rand-ability)
        const-mod (score-modifier constitution)]
    {:strength strength
     :dexterity dexterity
     :constitution constitution
     :intelligence intelligence
     :wisdom wisdom
     :charisma charisma
     :hitpoints (+ 10 const-mod)}))