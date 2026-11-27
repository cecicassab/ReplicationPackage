(ns meetup)

(defn meetup [month year weekday week]
  (let [start-date (java.util.Date. (int year) (dec (java.util.Calendar/MONTH (java.util.GregorianCalendar.))) 1)
        first-weekday (java.util.Calendar/DAY_OF_WEEK start-date)
        days-to-first-weekday (- first-weekday (case weekday "Monday" 2 "Tuesday" 3 "Wednesday" 4 "Thursday" 5 "Friday" 6 "Saturday" 7 "Sunday" 1))]
    (loop [date (java.util.Date. (int year) (dec (java.util.Calendar/MONTH (java.util.GregorianCalendar.))) (inc days-to-first-weekday))]
      (let [current-weekday (java.util.Calendar/DAY_OF_WEEK date)]
        (cond
          (= current-weekday (case weekday "Monday" 2 "Tuesday" 3 "Wednesday" 4 "Thursday" 5 "Friday" 6 "Saturday" 7 "Sunday" 1))
          (case week
            "first" date
            "second" (do (when (>= (.getTime date) (.getTime (java.util.Date. (int year) (dec (java.util.Calendar/MONTH (java.util.GregorianCalendar.))) (inc days-to-first-weekday 7))))
                          (recur (java.util.Date. (.getTime date) (+ (.getTime date) 7))))
                      date)
            "third" (do (when (>= (.getTime date) (.getTime (java.util.Date. (int year) (dec (java.util.Calendar/MONTH (java.util.GregorianCalendar.))) (inc days-to-first-weekday 14))))
                          (recur (java.util.Date. (.getTime date) (+ (.getTime date) 7))))
                      date)
            "fourth" (do (when (>= (.getTime date) (.getTime (java.util.Date. (int year) (dec (java.util.Calendar/MONTH (java.util.GregorianCalendar.))) (inc days-to-first-weekday 21))))
                          (recur (java.util.Date. (.getTime date) (+ (.getTime date) 7))))
                      date)
            "last" (loop [last-date date]
                      (let [next-date (java.util.Date. (.getTime last-date) (+ (.getTime last-date) 7))]
                        (if (>= (.getTime next-date) (.getTime (java.util.Date. (int year) (java.util.Calendar/MONTH (java.util.GregorianCalendar.)) 1)))
                          last-date
                          (recur next-date))))
            "teenth" (do (when (and (>= (.getDate date) 13) (<= (.getDate date) 19))
                          date)
                      (recur (java.util.Date. (.getTime date) (+ (.getTime date) 7))))
            nil)))))