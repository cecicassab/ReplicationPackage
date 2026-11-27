(ns dnd-character)

(defn score-modifier
  "Calculates the modifier of the given score."
  [score]
  (Math/floor (/ (- score 10) 2)))

(defn rand-ability
  "Generates a random ability."
  []
  (let [rolls (map (fn [_] (inc (rand-int 6))) (range 4))]
    (apply + (take-last 3 (sort rolls)))))

(defn rand-character
  "Generates a random character."
  []
  (let [[strength dexterity constitution intelligence wisdom charisma] (repeatedly 6 rand-ability)]
    {:strength strength
     :dexterity dexterity
     :constitution constitution
     :intelligence intelligence
     :wisdom wisdom
     :charisma charisma
     :hitpoints (+ 10 (score-modifier constitution))}))