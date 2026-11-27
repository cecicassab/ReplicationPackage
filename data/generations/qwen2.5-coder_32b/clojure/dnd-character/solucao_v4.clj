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
        constitution (nth abilities 2)
        modifier (score-modifier constitution)]
    {:strength (nth abilities 0)
     :dexterity (nth abilities 1)
     :constitution constitution
     :intelligence (nth abilities 3)
     :wisdom (nth abilities 4)
     :charisma (nth abilities 5)
     :hitpoints (+ 10 modifier)}))