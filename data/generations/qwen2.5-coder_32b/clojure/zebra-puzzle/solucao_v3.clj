(ns zebra-puzzle)

(defn drinks-water
  "Returns who drinks water."
  []
  (let [houses (range 5)
        colors [:red :green :ivory :yellow :blue]
        nationalities [:englishman :spaniard :ukrainian :norwegian :japanese]
        pets [:dog :snails :fox :horse :zebra]
        drinks [:coffee :tea :milk :orange-juice :water]
        hobbies [:dancing :painter :reading :football :chess]
        constraints (fn [assignment]
                      (and
                       (= (assignment [:englishman :nationality]) (assignment [:red :color]))
                       (= (assignment [:spaniard :nationality]) (assignment [:dog :pet]))
                       (= (assignment [:green :color]) (assignment [:coffee :drink]))
                       (= (assignment [:ukrainian :nationality]) (assignment [:tea :drink]))
                       (= (assignment [:green :color]) (inc (assignment [:ivory :color])))
                       (= (assignment [:snails :pet]) (assignment [:dancing :hobby]))
                       (= (assignment [:yellow :color]) (assignment [:painter :hobby]))
                       (= (assignment [2 :house]) (assignment [:milk :drink]))
                       (= (assignment [0 :house]) (assignment [:norwegian :nationality]))
                       (or (= (assignment [:reading :hobby]) (inc (assignment [:fox :pet])))
                           (= (assignment [:reading :hobby]) (dec (assignment [:fox :pet]))))
                       (or (= (assignment [:painter :hobby]) (inc (assignment [:horse :pet])))
                           (= (assignment [:painter :hobby]) (dec (assignment [:horse :pet]))))
                       (= (assignment [:football :hobby]) (assignment [:orange-juice :drink]))
                       (= (assignment [:japanese :nationality]) (assignment [:chess :hobby]))
                       (or (= (assignment [:norwegian :nationality]) (inc (assignment [:blue :color])))
                           (= (assignment [:norwegian :nationality]) (dec (assignment [:blue :color]))))))]
    (first (for [color-perm (permutations colors)
                  nationality-perm (permutations nationalities)
                  pet-perm (permutations pets)
                  drink-perm (permutations drinks)
                  hobby-perm (permutations hobbies)
                  :let [assignment (merge (zipmap (map #(vector % :color) houses) color-perm)
                                         (zipmap (map #(vector % :nationality) houses) nationality-perm)
                                         (zipmap (map #(vector % :pet) houses) pet-perm)
                                         (zipmap (map #(vector % :drink) houses) drink-perm)
                                         (zipmap (map #(vector % :hobby) houses) hobby-perm)
                                         (zipmap (map #(vector % :house) houses) houses))]
                  :when (constraints assignment)]
             (cond
               (= (assignment [:water :drink]) (assignment [:englishman :nationality])) :englishman
               (= (assignment [:water :drink]) (assignment [:spaniard :nationality])) :spaniard
               (= (assignment [:water :drink]) (assignment [:ukrainian :nationality])) :ukrainian
               (= (assignment [:water :drink]) (assignment [:norwegian :nationality])) :norwegian
               (= (assignment [:water :drink]) (assignment [:japanese :nationality])) :japanese)))))

(defn owns-zebra
  "Returns who owns the zebra."
  []
  (let [houses (range 5)
        colors [:red :green :ivory :yellow :blue]
        nationalities [:englishman :spaniard :ukrainian :norwegian :japanese]
        pets [:dog :snails :fox :horse :zebra]
        drinks [:coffee :tea :milk :orange-juice :water]
        hobbies [:dancing :painter :reading :football :chess]
        constraints (fn [assignment]
                      (and
                       (= (assignment [:englishman :nationality]) (assignment [:red :color]))
                       (= (assignment [:spaniard :nationality]) (assignment [:dog :pet]))
                       (= (assignment [:green :color]) (assignment [:coffee :drink]))
                       (= (assignment [:ukrainian :nationality]) (assignment [:tea :drink]))
                       (= (assignment [:green :color]) (inc (assignment [:ivory :color])))
                       (= (assignment [:snails :pet]) (assignment [:dancing :hobby]))
                       (= (assignment [:yellow :color]) (assignment [:painter :hobby]))
                       (= (assignment [2 :house]) (assignment [:milk :drink]))
                       (= (assignment [0 :house]) (assignment [:norwegian :nationality]))
                       (or (= (assignment [:reading :hobby]) (inc (assignment [:fox :pet])))
                           (= (assignment [:reading :hobby]) (dec (assignment [:fox :pet]))))
                       (or (= (assignment [:painter :hobby]) (inc (assignment [:horse :pet])))
                           (= (assignment [:painter :hobby]) (dec (assignment [:horse :pet]))))
                       (= (assignment [:football :hobby]) (assignment [:orange-juice :drink]))
                       (= (assignment [:japanese :nationality]) (assignment [:chess :hobby]))
                       (or (= (assignment [:norwegian :nationality]) (inc (assignment [:blue :color])))
                           (= (assignment [:norwegian :nationality]) (dec (assignment [:blue :color]))))))]
    (first (for [color-perm (permutations colors)
                  nationality-perm (permutations nationalities)
                  pet-perm (permutations pets)
                  drink-perm (permutations drinks)
                  hobby-perm (permutations hobbies)
                  :let [assignment (merge (zipmap (map #(vector % :color) houses) color-perm)
                                         (zipmap (map #(vector % :nationality) houses) nationality-perm)
                                         (zipmap (map #(vector % :pet) houses) pet-perm)
                                         (zipmap (map #(vector % :drink) houses) drink-perm)
                                         (zipmap (map #(vector % :hobby) houses) hobby-perm)
                                         (zipmap (map #(vector % :house) houses) houses))]
                  :when (constraints assignment)]
             (cond
               (= (assignment [:zebra :pet]) (assignment [:englishman :nationality])) :englishman
               (= (assignment [:zebra :pet]) (assignment [:spaniard :nationality])) :spaniard
               (= (assignment [:zebra :pet]) (assignment [:ukrainian :nationality])) :ukrainian
               (= (assignment [:zebra :pet]) (assignment [:norwegian :nationality])) :norwegian
               (= (assignment [:zebra :pet]) (assignment [:japanese :nationality])) :japanese)))))