(ns meetup)

(defn meetup [month year weekday week]
  (let [start-date (java.util.GregorianCalendar. year (dec month) 1)
        weekday-int (case weekday
                      "Monday" 2
                      "Tuesday" 3
                      "Wednesday" 4
                      "Thursday" 5
                      "Friday" 6
                      "Saturday" 7
                      "Sunday" 1)
        teenth-days [13 14 15 16 17 18 19]]
    (loop [date (java.util.Date. (.getTime start-date))]
      (let [day-of-week (.get date java.util.Calendar/DAY_OF_WEEK)]
        (if (= day-of-week weekday-int)
          (case week
            "first" (if (= (.get date java.util.Calendar/DAY_OF_MONTH) 1)
                      date
                      (recur (java.util.Date. (+ (.getTime date) (* 24 60 60 1000))))))
            "second" (recur (java.util.Date. (+ (.getTime date) (* 24 60 60 1000))))
            "third" (recur (java.util.Date. (+ (.getTime date) (* 24 60 60 1000))))
            "fourth" (recur (java.util.Date. (+ (.getTime date) (* 24 60 60 1000))))
            "last" (loop [last-date date]
                      (let [next-date (java.util.Date. (+ (.getTime last-date) (* 24 60 60 1000)))]
                        (if (and (> (.get next-date java.util.Calendar/DAY_OF_MONTH) (.get last-date java.util.Calendar/DAY_OF_MONTH))
                                (= (.get next-date java.util.Calendar/DAY_OF_WEEK) weekday-int))
                          next-date
                          (recur next-date))))
            "teenth" (let [day (.get date java.util.Calendar/DAY_OF_MONTH)]
                        (if (contains? teenth-days day)
                          date
                          (recur (java.util.Date. (+ (.getTime date) (* 24 60 60 1000)))))))
          (recur (java.util.Date. (+ (.getTime date) (* 24 60 60 1000))))))))))