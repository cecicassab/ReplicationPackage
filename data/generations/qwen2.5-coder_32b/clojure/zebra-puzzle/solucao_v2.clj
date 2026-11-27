(ns zebra-puzzle)

(defn drinks-water
  "Returns who drinks water."
  []
  (let [houses (range 1 6)
        colors [:red :green :ivory :yellow :blue]
        nationalities [:englishman :spaniard :ukrainian :norwegian :japanese]
        pets [:dog :snails :fox :horse :zebra]
        drinks [:coffee :tea :milk :orange-juice :water]
        hobbies [:dancing :painting :reading :football :chess]
        constraints (fn [assignment]
                      (and
                       (= (assignment [:englishman :house]) (assignment [:red :house]))
                       (= (assignment [:spaniard :pet]) :dog)
                       (= (assignment [:green :drink]) :coffee)
                       (= (assignment [:ukrainian :drink]) :tea)
                       (= (assignment [:green :house]) (inc (assignment [:ivory :house])))
                       (= (assignment [:snails :hobby]) :dancing)
                       (= (assignment [:yellow :hobby]) :painting)
                       (= (assignment [:middle :drink]) :milk)
                       (= (assignment [:norwegian :house]) 1)
                       (or (= (assignment [:reading :house]) (dec (assignment [:fox :house])))
                           (= (assignment [:reading :house]) (inc (assignment [:fox :house]))))
                       (or (= (assignment [:painting :house]) (dec (assignment [:horse :house])))
                           (= (assignment [:painting :house]) (inc (assignment [:horse :house]))))
                       (= (assignment [:football :drink]) :orange-juice)
                       (= (assignment [:japanese :hobby]) :chess)
                       (or (= (assignment [:norwegian :house]) (dec (assignment [:blue :house])))
                           (= (assignment [:norwegian :house]) (inc (assignment [:blue :house]))))))]
    (first (for [color-perm (permutations colors)
                 nationality-perm (permutations nationalities)
                 pet-perm (permutations pets)
                 drink-perm (permutations drinks)
                 hobby-perm (permutations hobbies)
                 :let [assignment (merge
                                   (zipmap (map #(vector % :house) nationalities) houses)
                                   (zipmap (map #(vector % :color) nationalities) color-perm)
                                   (zipmap (map #(vector % :pet) nationalities) pet-perm)
                                   (zipmap (map #(vector % :drink) nationalities) drink-perm)
                                   (zipmap (map #(vector % :hobby) nationalities) hobby-perm)
                                   {:middle {:house 3}})]
                 :when (constraints assignment)]
             (cond
               (= (assignment [:water :drink]) :water) (assignment [:water :nationality])
               (= (assignment [:zebra :pet]) :zebra) (assignment [:zebra :nationality])))))

(defn owns-zebra
  "Returns who owns the zebra."
  []
  (let [houses (range 1 6)
        colors [:red :green :ivory :yellow :blue]
        nationalities [:englishman :spaniard :ukrainian :norwegian :japanese]
        pets [:dog :snails :fox :horse :zebra]
        drinks [:coffee :tea :milk :orange-juice :water]
        hobbies [:dancing :painting :reading :football :chess]
        constraints (fn [assignment]
                      (and
                       (= (assignment [:englishman :house]) (assignment [:red :house]))
                       (= (assignment [:spaniard :pet]) :dog)
                       (= (assignment [:green :drink]) :coffee)
                       (= (assignment [:ukrainian :drink]) :tea)
                       (= (assignment [:green :house]) (inc (assignment [:ivory :house])))
                       (= (assignment [:snails :hobby]) :dancing)
                       (= (assignment [:yellow :hobby]) :painting)
                       (= (assignment [:middle :drink]) :milk)
                       (= (assignment [:norwegian :house]) 1)
                       (or (= (assignment [:reading :house]) (dec (assignment [:fox :house])))
                           (= (assignment [:reading :house]) (inc (assignment [:fox :house]))))
                       (or (= (assignment [:painting :house]) (dec (assignment [:horse :house])))
                           (= (assignment [:painting :house]) (inc (assignment [:horse :house]))))
                       (= (assignment [:football :drink]) :orange-juice)
                       (= (assignment [:japanese :hobby]) :chess)
                       (or (= (assignment [:norwegian :house]) (dec (assignment [:blue :house])))
                           (= (assignment [:norwegian :house]) (inc (assignment [:blue :house]))))))]
    (first (for [color-perm (permutations colors)
                 nationality-perm (permutations nationalities)
                 pet-perm (permutations pets)
                 drink-perm (permutations drinks)
                 hobby-perm (permutations hobbies)
                 :let [assignment (merge
                                   (zipmap (map #(vector % :house) nationalities) houses)
                                   (zipmap (map #(vector % :color) nationalities) color-perm)
                                   (zipmap (map #(vector % :pet) nationalities) pet-perm)
                                   (zipmap (map #(vector % :drink) nationalities) drink-perm)
                                   (zipmap (map #(vector % :hobby) nationalities) hobby-perm)
                                   {:middle {:house 3}})]
                 :when (constraints assignment)]
             (when (= (assignment [:zebra :pet]) :zebra)
               (assignment [:zebra :nationality])))))

(defn permutations
  [coll]
  (if (seq (rest coll))
    (apply concat (for [x coll]
                    (map #(cons x %) (permutations (remove #(= % x) coll)))))
    (list coll)))