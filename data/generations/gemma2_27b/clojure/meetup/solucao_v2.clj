(ns meetup)

(defn meetup [month year weekday week]
  (let [start-date (java.util.Date. (int year) (dec (java.util.Calendar/MONTH (java.util.GregorianCalendar.))) 1)
        start-day (java.util.Calendar. start-date)
        weekday-map {"Monday" 2 "Tuesday" 3 "Wednesday" 4 "Thursday" 5 "Friday" 6 "Saturday" 7 "Sunday" 1}]
    (loop [day (inc (java.util.Calendar/DAY_OF_WEEK start-day))]
      (cond
        (= (java.util.Calendar/DAY_OF_MONTH day) 1) (recur (inc day))
        (= (java.util.Calendar/DAY_OF_WEEK day) (weekday-map weekday))
        (case week
          "first" (if (= (java.util.Calendar/DAY_OF_MONTH day) (java.util.Calendar/DAY_OF_MONTH start-day))
                     (java.util.Date. (java.util.Calendar/YEAR day) (java.util.Calendar/MONTH day) (java.util.Calendar/DAY_OF_MONTH day))
                     (recur (inc day)))
          "second" (if (> (java.util.Calendar/DAY_OF_MONTH day) (java.util.Calendar/DAY_OF_MONTH start-day) 7)
                     (java.util.Date. (java.util.Calendar/YEAR day) (java.util.Calendar/MONTH day) (java.util.Calendar/DAY_OF_MONTH day))
                     (recur (inc day)))
          "third" (if (> (java.util.Calendar/DAY_OF_MONTH day) (java.util.Calendar/DAY_OF_MONTH start-day) 14)
                     (java.util.Date. (java.util.Calendar/YEAR day) (java.util.Calendar/MONTH day) (java.util.Calendar/DAY_OF_MONTH day))
                     (recur (inc day)))
          "fourth" (if (> (java.util.Calendar/DAY_OF_MONTH day) (java.util.Calendar/DAY_OF_MONTH start-day) 21)
                     (java.util.Date. (java.util.Calendar/YEAR day) (java.util.Calendar/MONTH day) (java.util.Calendar/DAY_OF_MONTH day))
                     (recur (inc day)))
          "last" (if (>= (java.util.Calendar/DAY_OF_MONTH day) (java.util.Calendar/DAY_OF_MONTH (java.util.Calendar. (java.util.Date. (java.util.Calendar/YEAR day) (java.util.Calendar/MONTH day) (java.util.Calendar/DAY_OF_MONTH day))))))
                     (java.util.Date. (java.util.Calendar/YEAR day) (java.util.Calendar/MONTH day) (java.util.Calendar/DAY_OF_MONTH day))
                     (recur (inc day)))
          "teenth" (if (and (> (java.util.Calendar/DAY_OF_MONTH day) 12) (< (java.util.Calendar/DAY_OF_MONTH day) 20))
                     (java.util.Date. (java.util.Calendar/YEAR day) (java.util.Calendar/MONTH day) (java.util.Calendar/DAY_OF_MONTH day))
                     (recur (inc day))))
        :else (recur (inc day))))))