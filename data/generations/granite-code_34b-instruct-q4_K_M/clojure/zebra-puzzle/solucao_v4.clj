(ns zebra-puzzle)

(defn drinks-water
  "Returns who drinks water."
  []
  (let [houses {:red :englishman
                :ivory :spaniard
                :green :ukrainian
                :yellow :norwegian
                :blue :japanese}
        drinks {:englishman :water
                :spaniard :water
                :ukrainian :coffee
                :norwegian :tea
                :japanese :orange-juice}
        nationality (get houses :red)
        drink (get drinks nationality)]
    drink))

(defn owns-zebra
  "Returns who owns the zebra."
  []
  (let [houses {:red :englishman
                :ivory :spaniard
                :green :ukrainian
                :yellow :norwegian
                :blue :japanese}
        pets {:englishman :dog
              :spaniard :dog
              :ukrainian :horse
              :norwegian :snail
              :japanese :fox}
        nationality (get houses :ivory)
        pet (get pets nationality)]
    pet))