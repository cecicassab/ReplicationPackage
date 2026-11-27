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
                :norwegian :milk
                :japanese :orange-juice}
        nationality (houses :red)
        pet (houses :ivory)
        beverage (drinks nationality)
        hobby (houses :green)
        color (houses :yellow)]
    (drinks (houses color))))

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
              :japanese :fish}
        nationality (houses :red)
        pet (houses :ivory)
        beverage (houses :green)
        hobby (houses :yellow)
        color (houses :blue)]
    (pets (houses color))))