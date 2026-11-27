(ns meetup)

(defn meetup [month year weekday week]
  (let [days-in-month (case month
                         1 31 2 (if (or (and (year % 4 = 0) (not (year % 100 = 0))) (year % 400 = 0)) 29 28) 31 30 31 30 31 31 30 31 30 31)
        first-day (java.time.LocalDate/of year month 1)
        first-weekday (.getDayOfWeek first-day)
        weekday-offset (- (.getValue weekday) (.getValue first-weekday) 1)]
    (if (>= weekday-offset 0)
      (java.time.LocalDate/of year month (+ 1 weekday-offset))
      (java.time.LocalDate/of year month (+ 8 weekday-offset)))
    (case week
      "first" (java.time.LocalDate/of year month (+ 1 weekday-offset))
      "second" (java.time.LocalDate/of year month (+ 8 weekday-offset))
      "third" (java.time.LocalDate/of year month (+ 15 weekday-offset))
      "fourth" (java.time.LocalDate/of year month (+ 22 weekday-offset))
      "last" (java.time.LocalDate/of year month (- days-in-month (- (.getValue weekday) (.getValue (.getDayOfWeek (java.time.LocalDate/of year month days-in-month)))))))
      "teenth" (let [teenth-day (range 13 20)]
                 (first (filter #(= (.getValue (.getDayOfWeek (java.time.LocalDate/of year month %))) (.getValue weekday)) teenth-day))))