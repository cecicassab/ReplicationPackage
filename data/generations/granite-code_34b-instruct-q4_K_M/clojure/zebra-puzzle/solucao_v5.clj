(ns zebra-puzzle)

(defn drinks-water
  "Returns who drinks water."
  []
  (let [houses ["blue" "green" "ivory" "orange" "red"]
        nationalities ["englishman" "norwegian" "spaniard" "ukrainian" "japanese"]
        pets ["dog" "horse" "snail" "fox" "zebra"]
        drinks ["coffee" "milk" "tea" "water" "orange juice"]
        hobbies ["chess" "dancing" "football" "playing" "reading"]
        people (for [house houses
                     nationality nationalities
                     :when (= house (get { "englishman" "red"
                                           "spaniard" "dog"
                                           "ukrainian" "tea"
                                           "japanese" "orange juice"
                                           "norwegian" (first houses) } nationality))]
                 {:house house :nationality nationality :pet (get { "englishman" "dog"
                                                                   "spaniard" "dog"
                                                                   "ukrainian" "fox"
                                                                   "japanese" "horse"
                                                                   "norwegian" (first pets) } nationality) :drink (get { "englishman" "coffee"
                                                                                                     "spaniard" "milk"
                                                                                                     "ukrainian" "water"
                                                                                                     "japanese" "water"
                                                                                                     "norwegian" (first drinks) } nationality) :hobby (get { "englishman" "football"
                                                                                                     "spaniard" "playing"
                                                                                                     "ukrainian" "dancing"
                                                                                                     "japanese" "chess"
                                                                                                     "norwegian" (first hobbies) } nationality)})
        people (for [person people
                     :when (not= (get { "englishman" "coffee"
                                       "spaniard" "milk"
                                       "ukrainian" "water"
                                       "japanese" "orange juice"
                                       "norwegian" (first drinks) } (:nationality person)) (:drink person))]
                 (assoc person :drink (get { "englishman" "coffee"
                                            "spaniard" "milk"
                                            "ukrainian" "water"
                                            "japanese" "orange juice"
                                            "norwegian" (first drinks) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "red"
                                       "spaniard" "dog"
                                       "ukrainian" "fox"
                                       "japanese" "horse"
                                       "norwegian" (first houses) } (:nationality person)) (:house person))]
                 (assoc person :house (get { "englishman" "red"
                                            "spaniard" "dog"
                                            "ukrainian" "fox"
                                            "japanese" "horse"
                                            "norwegian" (first houses) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "dog"
                                       "spaniard" "dog"
                                       "ukrainian" "fox"
                                       "japanese" "horse"
                                       "norwegian" (first pets) } (:nationality person)) (:pet person))]
                 (assoc person :pet (get { "englishman" "dog"
                                          "spaniard" "dog"
                                          "ukrainian" "fox"
                                          "japanese" "horse"
                                          "norwegian" (first pets) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "football"
                                       "spaniard" "playing"
                                       "ukrainian" "dancing"
                                       "japanese" "chess"
                                       "norwegian" (first hobbies) } (:nationality person)) (:hobby person))]
                 (assoc person :hobby (get { "englishman" "football"
                                            "spaniard" "playing"
                                            "ukrainian" "dancing"
                                            "japanese" "chess"
                                            "norwegian" (first hobbies) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "red"
                                       "spaniard" "dog"
                                       "ukrainian" "tea"
                                       "japanese" "orange juice"
                                       "norwegian" (first houses) } (:nationality person)) (:house person))]
                 (assoc person :house (get { "englishman" "red"
                                            "spaniard" "dog"
                                            "ukrainian" "tea"
                                            "japanese" "orange juice"
                                            "norwegian" (first houses) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "dog"
                                       "spaniard" "dog"
                                       "ukrainian" "fox"
                                       "japanese" "horse"
                                       "norwegian" (first pets) } (:nationality person)) (:pet person))]
                 (assoc person :pet (get { "englishman" "dog"
                                          "spaniard" "dog"
                                          "ukrainian" "fox"
                                          "japanese" "horse"
                                          "norwegian" (first pets) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "football"
                                       "spaniard" "playing"
                                       "ukrainian" "dancing"
                                       "japanese" "chess"
                                       "norwegian" (first hobbies) } (:nationality person)) (:hobby person))]
                 (assoc person :hobby (get { "englishman" "football"
                                            "spaniard" "playing"
                                            "ukrainian" "dancing"
                                            "japanese" "chess"
                                            "norwegian" (first hobbies) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "coffee"
                                       "spaniard" "milk"
                                       "ukrainian" "water"
                                       "japanese" "orange juice"
                                       "norwegian" (first drinks) } (:nationality person)) (:drink person))]
                 (assoc person :drink (get { "englishman" "coffee"
                                            "spaniard" "milk"
                                            "ukrainian" "water"
                                            "japanese" "orange juice"
                                            "norwegian" (first drinks) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "red"
                                       "spaniard" "dog"
                                       "ukrainian" "fox"
                                       "japanese" "horse"
                                       "norwegian" (first houses) } (:nationality person)) (:house person))]
                 (assoc person :house (get { "englishman" "red"
                                            "spaniard" "dog"
                                            "ukrainian" "fox"
                                            "japanese" "horse"
                                            "norwegian" (first houses) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "dog"
                                       "spaniard" "dog"
                                       "ukrainian" "fox"
                                       "japanese" "horse"
                                       "norwegian" (first pets) } (:nationality person)) (:pet person))]
                 (assoc person :pet (get { "englishman" "dog"
                                          "spaniard" "dog"
                                          "ukrainian" "fox"
                                          "japanese" "horse"
                                          "norwegian" (first pets) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "football"
                                       "spaniard" "playing"
                                       "ukrainian" "dancing"
                                       "japanese" "chess"
                                       "norwegian" (first hobbies) } (:nationality person)) (:hobby person))]
                 (assoc person :hobby (get { "englishman" "football"
                                            "spaniard" "playing"
                                            "ukrainian" "dancing"
                                            "japanese" "chess"
                                            "norwegian" (first hobbies) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "coffee"
                                       "spaniard" "milk"
                                       "ukrainian" "water"
                                       "japanese" "orange juice"
                                       "norwegian" (first drinks) } (:nationality person)) (:drink person))]
                 (assoc person :drink (get { "englishman" "coffee"
                                            "spaniard" "milk"
                                            "ukrainian" "water"
                                            "japanese" "orange juice"
                                            "norwegian" (first drinks) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "red"
                                       "spaniard" "dog"
                                       "ukrainian" "fox"
                                       "japanese" "horse"
                                       "norwegian" (first houses) } (:nationality person)) (:house person))]
                 (assoc person :house (get { "englishman" "red"
                                            "spaniard" "dog"
                                            "ukrainian" "fox"
                                            "japanese" "horse"
                                            "norwegian" (first houses) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "dog"
                                       "spaniard" "dog"
                                       "ukrainian" "fox"
                                       "japanese" "horse"
                                       "norwegian" (first pets) } (:nationality person)) (:pet person))]
                 (assoc person :pet (get { "englishman" "dog"
                                          "spaniard" "dog"
                                          "ukrainian" "fox"
                                          "japanese" "horse"
                                          "norwegian" (first pets) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "football"
                                       "spaniard" "playing"
                                       "ukrainian" "dancing"
                                       "japanese" "chess"
                                       "norwegian" (first hobbies) } (:nationality person)) (:hobby person))]
                 (assoc person :hobby (get { "englishman" "football"
                                            "spaniard" "playing"
                                            "ukrainian" "dancing"
                                            "japanese" "chess"
                                            "norwegian" (first hobbies) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "coffee"
                                       "spaniard" "milk"
                                       "ukrainian" "water"
                                       "japanese" "orange juice"
                                       "norwegian" (first drinks) } (:nationality person)) (:drink person))]
                 (assoc person :drink (get { "englishman" "coffee"
                                            "spaniard" "milk"
                                            "ukrainian" "water"
                                            "japanese" "orange juice"
                                            "norwegian" (first drinks) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "red"
                                       "spaniard" "dog"
                                       "ukrainian" "fox"
                                       "japanese" "horse"
                                       "norwegian" (first houses) } (:nationality person)) (:house person))]
                 (assoc person :house (get { "englishman" "red"
                                            "spaniard" "dog"
                                            "ukrainian" "fox"
                                            "japanese" "horse"
                                            "norwegian" (first houses) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "dog"
                                       "spaniard" "dog"
                                       "ukrainian" "fox"
                                       "japanese" "horse"
                                       "norwegian" (first pets) } (:nationality person)) (:pet person))]
                 (assoc person :pet (get { "englishman" "dog"
                                          "spaniard" "dog"
                                          "ukrainian" "fox"
                                          "japanese" "horse"
                                          "norwegian" (first pets) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "football"
                                       "spaniard" "playing"
                                       "ukrainian" "dancing"
                                       "japanese" "chess"
                                       "norwegian" (first hobbies) } (:nationality person)) (:hobby person))]
                 (assoc person :hobby (get { "englishman" "football"
                                            "spaniard" "playing"
                                            "ukrainian" "dancing"
                                            "japanese" "chess"
                                            "norwegian" (first hobbies) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "coffee"
                                       "spaniard" "milk"
                                       "ukrainian" "water"
                                       "japanese" "orange juice"
                                       "norwegian" (first drinks) } (:nationality person)) (:drink person))]
                 (assoc person :drink (get { "englishman" "coffee"
                                            "spaniard" "milk"
                                            "ukrainian" "water"
                                            "japanese" "orange juice"
                                            "norwegian" (first drinks) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "red"
                                       "spaniard" "dog"
                                       "ukrainian" "fox"
                                       "japanese" "horse"
                                       "norwegian" (first houses) } (:nationality person)) (:house person))]
                 (assoc person :house (get { "englishman" "red"
                                            "spaniard" "dog"
                                            "ukrainian" "fox"
                                            "japanese" "horse"
                                            "norwegian" (first houses) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "dog"
                                       "spaniard" "dog"
                                       "ukrainian" "fox"
                                       "japanese" "horse"
                                       "norwegian" (first pets) } (:nationality person)) (:pet person))]
                 (assoc person :pet (get { "englishman" "dog"
                                          "spaniard" "dog"
                                          "ukrainian" "fox"
                                          "japanese" "horse"
                                          "norwegian" (first pets) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "football"
                                       "spaniard" "playing"
                                       "ukrainian" "dancing"
                                       "japanese" "chess"
                                       "norwegian" (first hobbies) } (:nationality person)) (:hobby person))]
                 (assoc person :hobby (get { "englishman" "football"
                                            "spaniard" "playing"
                                            "ukrainian" "dancing"
                                            "japanese" "chess"
                                            "norwegian" (first hobbies) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "coffee"
                                       "spaniard" "milk"
                                       "ukrainian" "water"
                                       "japanese" "orange juice"
                                       "norwegian" (first drinks) } (:nationality person)) (:drink person))]
                 (assoc person :drink (get { "englishman" "coffee"
                                            "spaniard" "milk"
                                            "ukrainian" "water"
                                            "japanese" "orange juice"
                                            "norwegian" (first drinks) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "red"
                                       "spaniard" "dog"
                                       "ukrainian" "fox"
                                       "japanese" "horse"
                                       "norwegian" (first houses) } (:nationality person)) (:house person))]
                 (assoc person :house (get { "englishman" "red"
                                            "spaniard" "dog"
                                            "ukrainian" "fox"
                                            "japanese" "horse"
                                            "norwegian" (first houses) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "dog"
                                       "spaniard" "dog"
                                       "ukrainian" "fox"
                                       "japanese" "horse"
                                       "norwegian" (first pets) } (:nationality person)) (:pet person))]
                 (assoc person :pet (get { "englishman" "dog"
                                          "spaniard" "dog"
                                          "ukrainian" "fox"
                                          "japanese" "horse"
                                          "norwegian" (first pets) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "football"
                                       "spaniard" "playing"
                                       "ukrainian" "dancing"
                                       "japanese" "chess"
                                       "norwegian" (first hobbies) } (:nationality person)) (:hobby person))]
                 (assoc person :hobby (get { "englishman" "football"
                                            "spaniard" "playing"
                                            "ukrainian" "dancing"
                                            "japanese" "chess"
                                            "norwegian" (first hobbies) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "coffee"
                                       "spaniard" "milk"
                                       "ukrainian" "water"
                                       "japanese" "orange juice"
                                       "norwegian" (first drinks) } (:nationality person)) (:drink person))]
                 (assoc person :drink (get { "englishman" "coffee"
                                            "spaniard" "milk"
                                            "ukrainian" "water"
                                            "japanese" "orange juice"
                                            "norwegian" (first drinks) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "red"
                                       "spaniard" "dog"
                                       "ukrainian" "fox"
                                       "japanese" "horse"
                                       "norwegian" (first houses) } (:nationality person)) (:house person))]
                 (assoc person :house (get { "englishman" "red"
                                            "spaniard" "dog"
                                            "ukrainian" "fox"
                                            "japanese" "horse"
                                            "norwegian" (first houses) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "dog"
                                       "spaniard" "dog"
                                       "ukrainian" "fox"
                                       "japanese" "horse"
                                       "norwegian" (first pets) } (:nationality person)) (:pet person))]
                 (assoc person :pet (get { "englishman" "dog"
                                          "spaniard" "dog"
                                          "ukrainian" "fox"
                                          "japanese" "horse"
                                          "norwegian" (first pets) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "football"
                                       "spaniard" "playing"
                                       "ukrainian" "dancing"
                                       "japanese" "chess"
                                       "norwegian" (first hobbies) } (:nationality person)) (:hobby person))]
                 (assoc person :hobby (get { "englishman" "football"
                                            "spaniard" "playing"
                                            "ukrainian" "dancing"
                                            "japanese" "chess"
                                            "norwegian" (first hobbies) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "coffee"
                                       "spaniard" "milk"
                                       "ukrainian" "water"
                                       "japanese" "orange juice"
                                       "norwegian" (first drinks) } (:nationality person)) (:drink person))]
                 (assoc person :drink (get { "englishman" "coffee"
                                            "spaniard" "milk"
                                            "ukrainian" "water"
                                            "japanese" "orange juice"
                                            "norwegian" (first drinks) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "red"
                                       "spaniard" "dog"
                                       "ukrainian" "fox"
                                       "japanese" "horse"
                                       "norwegian" (first houses) } (:nationality person)) (:house person))]
                 (assoc person :house (get { "englishman" "red"
                                            "spaniard" "dog"
                                            "ukrainian" "fox"
                                            "japanese" "horse"
                                            "norwegian" (first houses) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "dog"
                                       "spaniard" "dog"
                                       "ukrainian" "fox"
                                       "japanese" "horse"
                                       "norwegian" (first pets) } (:nationality person)) (:pet person))]
                 (assoc person :pet (get { "englishman" "dog"
                                          "spaniard" "dog"
                                          "ukrainian" "fox"
                                          "japanese" "horse"
                                          "norwegian" (first pets) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "football"
                                       "spaniard" "playing"
                                       "ukrainian" "dancing"
                                       "japanese" "chess"
                                       "norwegian" (first hobbies) } (:nationality person)) (:hobby person))]
                 (assoc person :hobby (get { "englishman" "football"
                                            "spaniard" "playing"
                                            "ukrainian" "dancing"
                                            "japanese" "chess"
                                            "norwegian" (first hobbies) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "coffee"
                                       "spaniard" "milk"
                                       "ukrainian" "water"
                                       "japanese" "orange juice"
                                       "norwegian" (first drinks) } (:nationality person)) (:drink person))]
                 (assoc person :drink (get { "englishman" "coffee"
                                            "spaniard" "milk"
                                            "ukrainian" "water"
                                            "japanese" "orange juice"
                                            "norwegian" (first drinks) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "red"
                                       "spaniard" "dog"
                                       "ukrainian" "fox"
                                       "japanese" "horse"
                                       "norwegian" (first houses) } (:nationality person)) (:house person))]
                 (assoc person :house (get { "englishman" "red"
                                            "spaniard" "dog"
                                            "ukrainian" "fox"
                                            "japanese" "horse"
                                            "norwegian" (first houses) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "dog"
                                       "spaniard" "dog"
                                       "ukrainian" "fox"
                                       "japanese" "horse"
                                       "norwegian" (first pets) } (:nationality person)) (:pet person))]
                 (assoc person :pet (get { "englishman" "dog"
                                          "spaniard" "dog"
                                          "ukrainian" "fox"
                                          "japanese" "horse"
                                          "norwegian" (first pets) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "football"
                                       "spaniard" "playing"
                                       "ukrainian" "dancing"
                                       "japanese" "chess"
                                       "norwegian" (first hobbies) } (:nationality person)) (:hobby person))]
                 (assoc person :hobby (get { "englishman" "football"
                                            "spaniard" "playing"
                                            "ukrainian" "dancing"
                                            "japanese" "chess"
                                            "norwegian" (first hobbies) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "coffee"
                                       "spaniard" "milk"
                                       "ukrainian" "water"
                                       "japanese" "orange juice"
                                       "norwegian" (first drinks) } (:nationality person)) (:drink person))]
                 (assoc person :drink (get { "englishman" "coffee"
                                            "spaniard" "milk"
                                            "ukrainian" "water"
                                            "japanese" "orange juice"
                                            "norwegian" (first drinks) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "red"
                                       "spaniard" "dog"
                                       "ukrainian" "fox"
                                       "japanese" "horse"
                                       "norwegian" (first houses) } (:nationality person)) (:house person))]
                 (assoc person :house (get { "englishman" "red"
                                            "spaniard" "dog"
                                            "ukrainian" "fox"
                                            "japanese" "horse"
                                            "norwegian" (first houses) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "dog"
                                       "spaniard" "dog"
                                       "ukrainian" "fox"
                                       "japanese" "horse"
                                       "norwegian" (first pets) } (:nationality person)) (:pet person))]
                 (assoc person :pet (get { "englishman" "dog"
                                          "spaniard" "dog"
                                          "ukrainian" "fox"
                                          "japanese" "horse"
                                          "norwegian" (first pets) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "football"
                                       "spaniard" "playing"
                                       "ukrainian" "dancing"
                                       "japanese" "chess"
                                       "norwegian" (first hobbies) } (:nationality person)) (:hobby person))]
                 (assoc person :hobby (get { "englishman" "football"
                                            "spaniard" "playing"
                                            "ukrainian" "dancing"
                                            "japanese" "chess"
                                            "norwegian" (first hobbies) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "coffee"
                                       "spaniard" "milk"
                                       "ukrainian" "water"
                                       "japanese" "orange juice"
                                       "norwegian" (first drinks) } (:nationality person)) (:drink person))]
                 (assoc person :drink (get { "englishman" "coffee"
                                            "spaniard" "milk"
                                            "ukrainian" "water"
                                            "japanese" "orange juice"
                                            "norwegian" (first drinks) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "red"
                                       "spaniard" "dog"
                                       "ukrainian" "fox"
                                       "japanese" "horse"
                                       "norwegian" (first houses) } (:nationality person)) (:house person))]
                 (assoc person :house (get { "englishman" "red"
                                            "spaniard" "dog"
                                            "ukrainian" "fox"
                                            "japanese" "horse"
                                            "norwegian" (first houses) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "dog"
                                       "spaniard" "dog"
                                       "ukrainian" "fox"
                                       "japanese" "horse"
                                       "norwegian" (first pets) } (:nationality person)) (:pet person))]
                 (assoc person :pet (get { "englishman" "dog"
                                          "spaniard" "dog"
                                          "ukrainian" "fox"
                                          "japanese" "horse"
                                          "norwegian" (first pets) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "football"
                                       "spaniard" "playing"
                                       "ukrainian" "dancing"
                                       "japanese" "chess"
                                       "norwegian" (first hobbies) } (:nationality person)) (:hobby person))]
                 (assoc person :hobby (get { "englishman" "football"
                                            "spaniard" "playing"
                                            "ukrainian" "dancing"
                                            "japanese" "chess"
                                            "norwegian" (first hobbies) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "coffee"
                                       "spaniard" "milk"
                                       "ukrainian" "water"
                                       "japanese" "orange juice"
                                       "norwegian" (first drinks) } (:nationality person)) (:drink person))]
                 (assoc person :drink (get { "englishman" "coffee"
                                            "spaniard" "milk"
                                            "ukrainian" "water"
                                            "japanese" "orange juice"
                                            "norwegian" (first drinks) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "red"
                                       "spaniard" "dog"
                                       "ukrainian" "fox"
                                       "japanese" "horse"
                                       "norwegian" (first houses) } (:nationality person)) (:house person))]
                 (assoc person :house (get { "englishman" "red"
                                            "spaniard" "dog"
                                            "ukrainian" "fox"
                                            "japanese" "horse"
                                            "norwegian" (first houses) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "dog"
                                       "spaniard" "dog"
                                       "ukrainian" "fox"
                                       "japanese" "horse"
                                       "norwegian" (first pets) } (:nationality person)) (:pet person))]
                 (assoc person :pet (get { "englishman" "dog"
                                          "spaniard" "dog"
                                          "ukrainian" "fox"
                                          "japanese" "horse"
                                          "norwegian" (first pets) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "football"
                                       "spaniard" "playing"
                                       "ukrainian" "dancing"
                                       "japanese" "chess"
                                       "norwegian" (first hobbies) } (:nationality person)) (:hobby person))]
                 (assoc person :hobby (get { "englishman" "football"
                                            "spaniard" "playing"
                                            "ukrainian" "dancing"
                                            "japanese" "chess"
                                            "norwegian" (first hobbies) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "coffee"
                                       "spaniard" "milk"
                                       "ukrainian" "water"
                                       "japanese" "orange juice"
                                       "norwegian" (first drinks) } (:nationality person)) (:drink person))]
                 (assoc person :drink (get { "englishman" "coffee"
                                            "spaniard" "milk"
                                            "ukrainian" "water"
                                            "japanese" "orange juice"
                                            "norwegian" (first drinks) } (:nationality person))))
        people (for [person people
                     :when (not= (get { "englishman" "red"
                                       "spaniard" "dog"
                                       "ukrainian" "fox"
                                       "japanese" "horse"
                                       "norwegian" (first houses) } (:nationality person)) (:house person))]
                 (assoc person :house (get { "englishman" "red"
                                            "spaniard" "dog"
                                            "ukrainian" "fox"
                                            "