(ns meetup)

(defn meetup [month year weekday week]
  (let [days-in-month (case month
                        1 31 2 (if (and (zero? (mod year 4)) (or (not= year 1900) (zero? (mod year 100)) (zero? (mod year 400)))) 29 28) 31 30 31 30 31)
        first-day (java.time.LocalDate/of year month 1)
        target-day (.getDayOfWeek first-day)
        day-offset (if (<= (.getValue target-day) (.getValue weekday)) 
                    (- (.getValue weekday) (.getValue target-day)) 
                    (+ 7 (- (.getValue weekday) (.getValue target-day))))
        first-weekday (java.time.LocalDate/of year month (+ 1 day-offset))
        teenth-day (if (= week "teenth")
                      (java.time.LocalDate/of year month 13)
                      (java.time.LocalDate/of year month 1))]
    (cond
      (= week "first") (.withDayOfMonth first-weekday (java.time.LocalDate/of year month 1))
      (= week "second") (.withDayOfMonth first-weekday (+ 7 (java.time.LocalDate/of year month 1)))
      (= week "third") (.withDayOfMonth first-weekday (+ 14 (java.time.LocalDate/of year month 1)))
      (= week "fourth") (.withDayOfMonth first-weekday (+ 21 (java.time.LocalDate/of year month 1)))
      (= week "last") (java.time.LocalDate/of year month days-in-month)
      (= week "teenth") (java.time.LocalDate/of year month (if (<= (.getDayOfMonth teenth-day) 13) (.getDayOfMonth teenth-day) (+ 14 (.getDayOfMonth teenth-day)))))))