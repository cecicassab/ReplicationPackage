(ns meetup)

(defn meetup [month year weekday week]
  (let [first-day-of-month (java.time.LocalDate/of year month 1)
        adjusted-day-of-week (mod (.get first-day-of-month) -1)
        adjusted-day-of-month (if (= week "teenth") 13 1)
        days-to-add (condp = week
                      "first" 0
                      "second" 7
                      "third" 14
                      "fourth" 21
                      "last" (- 31 adjusted-day-of-month)
                      "teenth" 13)
        target-day-of-week (.get (java.time.DayOfWeek/valueOf (name weekday)))
        days-to-add (if (< adjusted-day-of-week target-day-of-week)
                      (+ days-to-add 7) days-to-add)
        adjusted-date (.plusDays first-day-of-month days-to-add)]
    (.toString adjusted-date)))