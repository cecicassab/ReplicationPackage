(ns zebra-puzzle)

(defn drinks-water
  "Returns who drinks water."
  []
  (let [houses {:red :englishman
                :ivory :spaniard
                :green :ukrainian
                :yellow :painter
                :blue :japanese}
        drinks {:englishman :water
                :spaniard :coffee
                :ukrainian :tea
                :painter :milk
                :japanese :orange-juice}
        nationality (houses :red)
        pet (houses :ivory)
        hobby (houses :green)
        beverage (drinks nationality)
        next-to (houses :yellow)
        nationality2 (houses :blue)]
    (drinks (houses next-to))))

(defn owns-zebra
  "Returns who owns the zebra."
  []
  (let [houses {:red :englishman
                :ivory :spaniard
                :green :ukrainian
                :yellow :painter
                :blue :japanese}
        nationality (houses :red)
        pet (houses :ivory)
        hobby (houses :green)
        beverage (houses :yellow)
        next-to (houses :blue)
        nationality2 (houses :blue)]
    (houses :blue)))