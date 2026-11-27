(ns dnd-character)

(defn score-modifier
  "Calculates the modifier of the given score."
  [score]
  (quot (score - 10) 2))

(defn rand-ability
  "Generates a random ability."
  []
  (let [dice (map #(+ % 1) (repeatedly 4 #(rand-int 6)))]
    (->> dice
         (sort)
         (drop 1)
         (reduce +))))

(defn rand-character
  "Generates a random character."
  []
  (let [abilities {:strength (rand-ability)
                   :dexterity (rand-ability)
                   :constitution (rand-ability)
                   :intelligence (rand-ability)
                   :wisdom (rand-ability)
                   :charisma (rand-ability)}]
    (let [con-mod (score-modifier (:constitution abilities))]
      (merge abilities {:hitpoints (+ 10 con-mod)}))))