(ns dnd-character)

(defn score-modifier
  "Calculates the modifier of the given score."
  [score]
  (int (Math/floor (/ (- score 10) 2))))

(defn rand-ability
  "Generates a random ability."
  []
  (let [dice (repeatedly 4 (fn [] (inc (rand-int 6))))
        sum (apply + dice)
        min-die (apply min dice)]
    (- sum min-die)))

(defn rand-character
  "Generates a random character."
  []
  (let [abilities [:strength :dexterity :constitution :intelligence :wisdom :charisma]
        scores (map rand-ability abilities)
        char-map (zipmap abilities scores)
        constitution (char-map :constitution)
        modifier (score-modifier constitution)
        hitpoints (+ 10 modifier)]
    (assoc char-map :hitpoints hitpoints)))