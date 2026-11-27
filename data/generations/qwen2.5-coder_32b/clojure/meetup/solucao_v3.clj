(ns meetup)

(defn meetup [year month weekday week]
  (let [days-in-month (java.time.YearMonth/of year month)
        first-day (java.time.LocalDate/of year month 1)
        day-of-week (.getValue (.getDayOfWeek first-day))
        target-day (case weekday
                     "Monday" 1
                     "Tuesday" 2
                     "Wednesday" 3
                     "Thursday" 4
                     "Friday" 5
                     "Saturday" 6
                     "Sunday" 7)
        offset (- target-day day-of-week)
        first-weekday (if (neg? offset) (+ offset 7) offset)
        days (case week
               "first" first-weekday
               "second" (+ first-weekday 7)
               "third" (+ first-weekday 14)
               "fourth" (+ first-weekday 21)
               "last" (let [last-day (.lengthOfMonth days-in-month)]
                       (loop [day last-day]
                         (if (= (.getValue (.getDayOfWeek (java.time.LocalDate/of year month day))) target-day)
                           day
                           (recur (dec day)))))
               "teenth" (some #(when (= (.getValue (.getDayOfWeek (java.time.LocalDate/of year month %))) target-day) %)
                              (range 13 20)))]
    (java.time.LocalDate/of year month days)))