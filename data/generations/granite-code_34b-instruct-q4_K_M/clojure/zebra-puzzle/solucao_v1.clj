(ns zebra-puzzle)

(defn drinks-water
  "Returns who drinks water."
  []
  (let [houses {:red :englishman
                :ivory :spaniard
                :green :ukrainian
                :yellow :painter
                :blue :japanese}
        nationalities (set (vals houses))
        pets {:dog :spaniard
              :horse :japanese
              :fox :norwegian}
        beverages {:tea :ukrainian
                   :milk :norwegian
                   :coffee :green
                   :orange-juice :football-player}
        hobbies {:dancing :snail-owner
                 :chess :japanese
                 :reading :reader}
        all-facts (concat nationalities pets beverages hobbies)]
    (houses (first (filter #(= :tea (val %)) all-facts)))))

(defn owns-zebra
  "Returns who owns the zebra."
  []
  (let [houses {:red :englishman
                :ivory :spaniard
                :green :ukrainian
                :yellow :painter
                :blue :japanese}
        nationalities (set (vals houses))
        pets {:dog :spaniard
              :horse :japanese
              :fox :norwegian
              :zebra :painter}
        beverages {:tea :ukrainian
                   :milk :norwegian
                   :coffee :green
                   :orange-juice :football-player}
        hobbies {:dancing :snail-owner
                 :chess :japanese
                 :reading :reader}
        all-facts (concat nationalities pets beverages hobbies)]
    (houses (first (filter #(= :zebra (val %)) all-facts)))))