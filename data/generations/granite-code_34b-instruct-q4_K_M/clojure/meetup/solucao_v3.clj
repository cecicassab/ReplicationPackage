(ns meetup)

(defn meetup [month year weekday week]
  (let [first-day-of-month (java.time.LocalDate/of year month 1)
        adjusted-month (if (= week "first") month (inc month))
        adjusted-year (if (and (= week "first") (< month 12)) year (inc year))
        last-day-of-month (java.time.LocalDate/of adjusted-year adjusted-month 1)
        adjusted-day (condp = week
                        "teenth" 13
                        "last" (- (.getDayOfMonth last-day-of-month) (.getDayOfMonth first-day-of-month))
                        (- (* 7 (inc (if (= week "second") 1 (if (= week "third") 2 (if (= week "fourth") 3 4)))))))
        adjusted-date (java.time.LocalDate/of year month adjusted-day)
        adjusted-weekday (.getDayOfMonth adjusted-date)]
    (condp = weekday
      (.getDayOfMonth (java.time.LocalDate/of year month 1)) (java.time.LocalDate/of year month 1)
      (.getDayOfMonth (java.time.LocalDate/of year month 31)) (java.time.LocalDate/of year month 31)
      (if (>= adjusted-weekday 8)
        (java.time.LocalDate/of adjusted-year adjusted-month adjusted-day)
        (java.time.LocalDate/of year month adjusted-day)))))