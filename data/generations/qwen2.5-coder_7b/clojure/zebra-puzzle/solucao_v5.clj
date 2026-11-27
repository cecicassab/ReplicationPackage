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
                  houses (mapv #(hash-map :color %1 :nationality %2 :pet %3 :drink %4 :hobby %5)
                               colors nationalities pets drinks hobbies)]
                  (fn solve-houses [houses]
                    (if (empty? houses)
                      houses
                      (let [current-house (first houses)
                            remaining-houses (rest houses)
                            valid-houses (filter #(and (not= (:color current-house) (:color %))
                                                       (not= (:nationality current-house) (:nationality %))
                                                       (not= (:pet current-house) (:pet %))
                                                       (not= (:drink current-house) (:drink %))
                                                       (not= (:hobby current-house) (:hobby %)))
                                                  remaining-houses)]
                        (if (empty? valid-houses)
                          nil
                          (some #(solve-houses (concat (vector current-house) %))
                                valid-houses))))))]
              (some #(if (and (= (:color %) "green") (= (:drink %) "coffee"))
                      (some #(if (= (:pet %) "zebra")
                              (:nationality %)
                              nil)
                            houses)
                      nil)
                    (solve-houses houses)))))]
    (solve)))

(defn owns-zebra
  "Returns who owns the zebra."
  []
  (letfn [(solve []
            (let [colors ["red" "green" "ivory" "yellow" "blue"]
                  nationalities ["Englishman" "Spaniard" "Ukrainian" "Norwegian" "Japanese"]
                  pets ["dog" "snail" "fox" "horse" "zebra"]
                  drinks ["coffee" "tea" "milk" "orange juice" "water"]
                  hobbies ["dancing" "painting" "reading" "football" "chess"]
                  houses (mapv #(hash-map :color %1 :nationality %2 :pet %3 :drink %4 :hobby %5)
                               colors nationalities pets drinks hobbies)]
                  (fn solve-houses [houses]
                    (if (empty? houses)
                      houses
                      (let [current-house (first houses)
                            remaining-houses (rest houses)
                            valid-houses (filter #(and (not= (:color current-house) (:color %))
                                                       (not= (:nationality current-house) (:nationality %))
                                                       (not= (:pet current-house) (:pet %))
                                                       (not= (:drink current-house) (:drink %))
                                                       (not= (:hobby current-house) (:hobby %)))
                                                  remaining-houses)]
                        (if (empty? valid-houses)
                          nil
                          (some #(solve-houses (concat (vector current-house) %))
                                valid-houses))))))]
              (some #(if (= (:pet %) "zebra")
                      (:nationality %)
                      nil)
                    (solve-houses houses)))))]
    (solve)))