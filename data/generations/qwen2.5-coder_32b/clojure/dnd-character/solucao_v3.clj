(ns dnd-character)

(defn score-modifier
  "Calculates the modifier of the given score."
  [score]
  (-> score (- 10) (quot 2)))

(defn rand-ability
  "Generates a random ability."
  []
  (->> (repeatedly 4 #(rand-int 6))
       (sort >)
       (take 3)
       (reduce +)))

(defn rand-character
  "Generates a random character."
  []
  (let [abilities (repeatedly 6 rand-ability)
        [strength dexterity constitution intelligence wisdom charisma] abilities
        hitpoints (+ 10 (score-modifier constitution))]
    {:strength strength
     :dexterity dexterity
     :constitution constitution
     :intelligence intelligence
     :wisdom wisdom
     :charisma charisma
     :hitpoints hitpoints}))