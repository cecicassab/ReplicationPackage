(ns meetup)

(defn meetup [month year weekday week]
  (let [days-in-month (case month
                        1 31 2 (if (and (<= year 1752) (or (and (even? year) (not (zero? (mod year 100)))) (odd? year))) 28 29) 31 30 31 30 31 31 30 31 30 31)
        start-day (java.time.LocalDate/of year month 1).getDayOfWeek]
    (let [weekday-offset (mod (- (.getValue weekday) (.getValue start-day)) 7)]
      (case week
        "first" (+ 1 weekday-offset)
        "second" (+ 8 weekday-offset)
        "third" (+ 15 weekday-offset)
        "fourth" (+ 22 weekday-offset)
        "last" (- days-in-month (mod (- days-in-month weekday-offset) 7))
        "teenth" (let [teenth-day (+ 13 weekday-offset)]
                   (if (<= teenth-day days-in-month)
                     teenth-day
                     (- teenth-day 7)))))))