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
        weekdays (map #(java.time.LocalDate/of year month %)
                      (range 1 (inc days-in-month)))
        filtered-weekdays (filter #(= (.getDayOfWeek %) (case weekday
                                                        "Monday" java.time.DayOfWeek/MONDAY
                                                        "Tuesday" java.time.DayOfWeek/TUESDAY
                                                        "Wednesday" java.time.DayOfWeek/WEDNESDAY
                                                        "Thursday" java.time.DayOfWeek/THURSDAY
                                                        "Friday" java.time.DayOfWeek/FRIDAY
                                                        "Saturday" java.time.DayOfWeek/SATURDAY
                                                        "Sunday" java.time.DayOfWeek/SUNDAY))
                                weekdays)
        teenth-weekdays (filter #(< 12 (.getDayOfMonth %) 20) filtered-weekdays)]
    (case week
      "first" (first filtered-weekdays)
      "second" (second filtered-weekdays)
      "third" (nth filtered-weekdays 2)
      "fourth" (nth filtered-weekdays 3)
      "last" (last filtered-weekdays)
      "teenth" (first teenth-weekdays))))