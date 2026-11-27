(ns meetup)

(defn meetup [month year weekday week]
  (let [start-date (java.util.Date. (int year) (dec (java.util.Calendar/MONTH (java.util.GregorianCalendar.))) 1)
        first-weekday (java.util.Calendar/DAY_OF_WEEK start-date)
        days-to-first-weekday (- first-weekday (case weekday "Monday" 2 "Tuesday" 3 "Wednesday" 4 "Thursday" 5 "Friday" 6 "Saturday" 7 "Sunday" 1))]
    (loop [date (java.util.Date. start-date)
           count 1]
      (if (= (java.util.Calendar/DAY_OF_WEEK date) (case weekday "Monday" 2 "Tuesday" 3 "Wednesday" 4 "Thursday" 5 "Friday" 6 "Saturday" 7 "Sunday" 1))
        (case week
          "first" (if (= count 1) date (recur (java.util.Date. (+ (.getTime date) 7)) (inc count)))
          "second" (if (= count 2) date (recur (java.util.Date. (+ (.getTime date) 7)) (inc count)))
          "third" (if (= count 3) date (recur (java.util.Date. (+ (.getTime date) 7)) (inc count)))
          "fourth" (if (= count 4) date (recur (java.util.Date. (+ (.getTime date) 7)) (inc count)))
          "last" (if (= count 5) date (recur (java.util.Date. (+ (.getTime date) 7)) (inc count)))
          "teenth" (if (and (>= (.getDate date) 13) (<= (.getDate date) 19)) date (recur (java.util.Date. (+ (.getTime date) 7)) (inc count))))
        (recur (java.util.Date. (+ (.getTime date) 7)) (inc count)))))))