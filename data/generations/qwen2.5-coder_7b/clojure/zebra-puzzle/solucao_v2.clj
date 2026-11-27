(ns zebra-puzzle)

(defn drinks-water
  "Returns who drinks water."
  []
  (letfn [(solve []
            (let [colors ["red" "green" "ivory" "yellow" "blue"]
                  nationalities ["Englishman" "Spaniard" "Ukrainian" "Norwegian" "Japanese"]
                  pets ["dog" "snail" "fox" "horse" "zebra"]
                  drinks ["coffee" "tea" "milk" "orange juice" "water"]
                  hobbies ["dancing" "painting" "reading" "football" "chess"]
                  houses (for [color colors
                               nationality nationalities
                               pet pets
                               drink drinks
                               hobby hobbies]
                           {:color color
                            :nationality nationality
                            :pet pet
                            :drink drink
                            :hobby hobby})]
              (first (filter (fn [house]
                              (and (= (:color house) "red")
                                   (= (:nationality house) "Englishman")
                                   (= (:pet house) "dog")
                                   (= (:drink house) "coffee")
                                   (= (:color (nth houses 1)) "green")
                                   (= (:drink (nth houses 1)) "tea")
                                   (= (:color (nth houses 2)) "ivory")
                                   (= (:hobby (nth houses 2)) "dancing")
                                   (= (:color (nth houses 3)) "yellow")
                                   (= (:hobby (nth houses 3)) "painting")
                                   (= (:drink (nth houses 4)) "milk")
                                   (= (:nationality (nth houses 0)) "Norwegian")
                                   (= (:pet (nth houses 1)) "fox")
                                   (= (:pet (nth houses 3)) "horse")
                                   (= (:drink (nth houses 4)) "orange juice")
                                   (= (:nationality (nth houses 4)) "Japanese")
                                   (= (:color (nth houses 0)) "blue")))
                            houses))))]
    (:drink (solve))))

(defn owns-zebra
  "Returns who owns the zebra."
  []
  (letfn [(solve []
            (let [colors ["red" "green" "ivory" "yellow" "blue"]
                  nationalities ["Englishman" "Spaniard" "Ukrainian" "Norwegian" "Japanese"]
                  pets ["dog" "snail" "fox" "horse" "zebra"]
                  drinks ["coffee" "tea" "milk" "orange juice" "water"]
                  hobbies ["dancing" "painting" "reading" "football" "chess"]
                  houses (for [color colors
                               nationality nationalities
                               pet pets
                               drink drinks
                               hobby hobbies]
                           {:color color
                            :nationality nationality
                            :pet pet
                            :drink drink
                            :hobby hobby})]
              (first (filter (fn [house]
                              (and (= (:color house) "red")
                                   (= (:nationality house) "Englishman")
                                   (= (:pet house) "dog")
                                   (= (:drink house) "coffee")
                                   (= (:color (nth houses 1)) "green")
                                   (= (:drink (nth houses 1)) "tea")
                                   (= (:color (nth houses 2)) "ivory")
                                   (= (:hobby (nth houses 2)) "dancing")
                                   (= (:color (nth houses 3)) "yellow")
                                   (= (:hobby (nth houses 3)) "painting")
                                   (= (:drink (nth houses 4)) "milk")
                                   (= (:nationality (nth houses 0)) "Norwegian")
                                   (= (:pet (nth houses 1)) "fox")
                                   (= (:pet (nth houses 3)) "horse")
                                   (= (:drink (nth houses 4)) "orange juice")
                                   (= (:nationality (nth houses 4)) "Japanese")
                                   (= (:color (nth houses 0)) "blue")))
                            houses))))]
    (:pet (solve))))