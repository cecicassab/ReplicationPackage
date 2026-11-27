(ns meetup)

(defn meetup [month year weekday week]
  (let [first-day-of-month (java.time.LocalDate/of year month 1)
        adjusted-month (if (= week "first") month (inc month))
        adjusted-year (if (and (= week "first") (< month 12)) year (inc year))
        last-day-of-month (java.time.LocalDate/of adjusted-year adjusted-month 1)
        adjusted-day (case weekday
                       "sunday" 1
                       "monday" 2
                       "tuesday" 3
                       "wednesday" 4
                       "thursday" 5
                       "friday" 6
                       "saturday" 7)
        adjusted-date (case week
                        "teenth" (if (<= 13 adjusted-day 19) adjusted-day (- adjusted-day 10))
                        "last" (- (.lengthOfMonth last-day-of-month) adjusted-day)
                        (+ (* (dec week) 7) adjusted-day))]
    (java.time.LocalDate/of adjusted-year month adjusted-date)))