(ns meetup)

(defn meetup [year month weekday week]
  (let [days-in-month (case month
                        1 31
                        2 (if (zero? (mod year 400))
                            29
                            (if (zero? (mod year 100))
                              28
                              (if (zero? (mod year 4))
                                29
                                28)))
                        3 31
                        4 30
                        5 31
                        6 30
                        7 31
                        8 31
                        9 30
                        10 31
                        11 30
                        12 31)
        weekdays (map #(java.util.Calendar/getInstance)
                      (range (.getTimeInMillis (java.util.Calendar/getInstance))
                             (+ (.getTimeInMillis (java.util.Calendar/getInstance))
                                (* 1000 60 60 24 days-in-month)))))
        filtered-weekdays (filter #(= (.get % java.util.Calendar/DAY_OF_WEEK) (case weekday
                                                                           "Monday" java.util.Calendar/MONDAY
                                                                           "Tuesday" java.util.Calendar/TUESDAY
                                                                           "Wednesday" java.util.Calendar/WEDNESDAY
                                                                           "Thursday" java.util.Calendar/THURSDAY
                                                                           "Friday" java.util.Calendar/FRIDAY
                                                                           "Saturday" java.util.Calendar/SATURDAY
                                                                           "Sunday" java.util.Calendar/SUNDAY))
                                weekdays)
        teenth-weekdays (filter #(< 12 (.get % java.util.Calendar/DAY_OF_MONTH) 20) filtered-weekdays)]
    (case week
      "first" (first filtered-weekdays)
      "second" (nth filtered-weekdays 1)
      "third" (nth filtered-weekdays 2)
      "fourth" (nth filtered-weekdays 3)
      "last" (last filtered-weekdays)
      "teenth" (first teenth-weekdays))))