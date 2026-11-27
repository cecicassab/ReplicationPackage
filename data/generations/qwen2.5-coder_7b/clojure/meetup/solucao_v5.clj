(ns meetup)

(defn meetup [month year weekday week]
  (let [days-in-month (case month
                        1 31 2 (if (and (not (zero? (mod year 4))) (or (zero? (mod year 100)) (zero? (mod year 400)))) 29 28) 3 31 4 30 5 31 6 30 7 31 8 31 9 30 10 31 11 30 12 31)
        start-day (java.time.LocalDate/of year month 1).getDayOfWeek]
    (let [weekday-offset (.getValue (java.time.DayOfWeek/valueOf (name weekday)))
          first-weekday (.getValue start-day)
          first-day-of-week (if (< first-weekday weekday-offset)
                              (- weekday-offset first-weekday)
                              (+ 7 (- weekday-offset first-weekday)))
          target-day (+ first-day-of-week (* (case week
                                              :first 0
                                              :second 7
                                              :third 14
                                              :fourth 21
                                              :last (- days-in-month 6)
                                              :teenth (if (< 13 first-day-of-week)
                                                        (- 13 first-day-of-week)
                                                        (+ 7 (- 13 first-day-of-week))))))]
      (java.time.LocalDate/of year month target-day))))