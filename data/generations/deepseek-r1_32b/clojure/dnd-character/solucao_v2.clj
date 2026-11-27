(ns dnd-character)

(defn score-modifier
  "Calculates the modifier of the given score."
  [score]
  (Math/floor (/ (score - 10) 2)))

(defn rand-ability
  "Generates a random ability."
  []
  (let [rolls (take 4 (repeatedly (fn [] (inc (rand-int 6))))]
    (apply + (take-last 3 (sort rolls)))))

(defn rand-character
  "Generates a random character."
  []
  (let [abilities [:strength :dexterity :constitution :intelligence :wisdom :charisma]
        scores (repeatedly 6 rand-ability)
        ability-scores (zipmap abilities scores)
        constitution-score (get ability-scores :constitution)
        con-mod (score-modifier constitution-score)
        hitpoints (+ 10 con-mod)]
    (assoc ability-scores :hitpoints hitpoints)))