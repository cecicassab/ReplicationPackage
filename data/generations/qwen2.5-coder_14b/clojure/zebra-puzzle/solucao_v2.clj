(ns zebra-puzzle)

(defn drinks-water
  "Returns who drinks water."
  []
  (let [houses (range 1 6)
        constraints
        (fn [state]
          (and
           (= (get state :nationality 1) :englishman)
           (= (get state :color 1) :red)
           (= (get state :pet 2) :dog)
           (= (get state :drink 3) :coffee)
           (= (get state :nationality 4) :ukrainian)
           (= (get state :drink 5) :tea)
           (= (get state :color 3) :green)
           (= (get state :color 2) :ivory)
           (= (get state :hobby 3) :dancing)
           (= (get state :color 5) :yellow)
           (= (get state :hobby 5) :painting)
           (= (get state :drink 3) :milk)
           (= (get state :nationality 1) :norwegian)
           (= (get state :pet 4) :fox)
           (= (get state :hobby 5) :painting)
           (= (get state :pet 5) :horse)
           (= (get state :drink 4) :orange-juice)
           (= (get state :nationality 5) :japanese)
           (= (get state :hobby 5) :chess)
           (= (get state :nationality 2) :norwegian)))]
    (first (for [nationality (permutations [:englishman :spaniard :ukrainian :norwegian :japanese])
                 color (permutations [:red :green :ivory :yellow :blue])
                 pet (permutations [:dog :snail :fox :horse :zebra])
                 drink (permutations [:coffee :tea :milk :orange-juice :water])
                 hobby (permutations [:dancing :painting :reading :football :chess])
                 :when (constraints {:nationality nationality :color color :pet pet :drink drink :hobby hobby})]
             (if (= (get drink (get nationality (.indexOf nationality :norwegian))) :water)
               (get nationality (.indexOf nationality :norwegian)))))))

(defn owns-zebra
  "Returns who owns the zebra."
  []
  (let [houses (range 1 6)
        constraints
        (fn [state]
          (and
           (= (get state :nationality 1) :englishman)
           (= (get state :color 1) :red)
           (= (get state :pet 2) :dog)
           (= (get state :drink 3) :coffee)
           (= (get state :nationality 4) :ukrainian)
           (= (get state :drink 5) :tea)
           (= (get state :color 3) :green)
           (= (get state :color 2) :ivory)
           (= (get state :hobby 3) :dancing)
           (= (get state :color 5) :yellow)
           (= (get state :hobby 5) :painting)
           (= (get state :drink 3) :milk)
           (= (get state :nationality 1) :norwegian)
           (= (get state :pet 4) :fox)
           (= (get state :hobby 5) :painting)
           (= (get state :pet 5) :horse)
           (= (get state :drink 4) :orange-juice)
           (= (get state :nationality 5) :japanese)
           (= (get state :hobby 5) :chess)
           (= (get state :nationality 2) :norwegian)))]
    (first (for [nationality (permutations [:englishman :spaniard :ukrainian :norwegian :japanese])
                 color (permutations [:red :green :ivory :yellow :blue])
                 pet (permutations [:dog :snail :fox :horse :zebra])
                 drink (permutations [:coffee :tea :milk :orange-juice :water])
                 hobby (permutations [:dancing :painting :reading :football :chess])
                 :when (constraints {:nationality nationality :color color :pet pet :drink drink :hobby hobby})]
             (if (= (get pet (get nationality (.indexOf nationality :norwegian))) :zebra)
               (get nationality (.indexOf nationality :norwegian)))))))

(defn permutations
  [coll]
  (if (empty? coll)
    [[]]
    (for [x coll
          xs (permutations (remove #{x} coll))]
      (cons x xs))))