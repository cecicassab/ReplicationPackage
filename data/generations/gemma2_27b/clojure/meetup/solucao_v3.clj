(ns meetup)

(defn meetup [month year weekday week]
  (let [start-date (java.util.Date. (int year) (dec (java.util.Calendar/MONTH (java.util.GregorianCalendar.))) 1)
        first-day (java.util.Calendar. start-date)
        weekdays (into {} (for [i (range 7)] [(.get (java.util.Calendar/DAY_OF_WEEK) (java.util.Calendar. start-date)) i]))
        target-weekday (weekdays weekday)]
    (cond
      (= week "first") (java.util.Date. (+ (.getTime start-date) (* 7 (- target-weekday (.get (.get first-day java.util.Calendar/DAY_OF_WEEK) 1))))))
      (= week "second") (java.util.Date. (+ (.getTime (java.util.Date. (+ (.getTime start-date) (* 7 (- target-weekday (.get (.get first-day java.util.Calendar/DAY_OF_WEEK) 1)))))) 7)))
      (= week "third") (java.util.Date. (+ (.getTime (java.util.Date. (+ (.getTime start-date) (* 7 (- target-weekday (.get (.get first-day java.util.Calendar/DAY_OF_WEEK) 1)))))) 14)))
      (= week "fourth") (java.util.Date. (+ (.getTime (java.util.Date. (+ (.getTime start-date) (* 7 (- target-weekday (.get (.get first-day java.util.Calendar/DAY_OF_WEEK) 1)))))) 21)))
      (= week "last") (let [last-day (java.util.Calendar. start-date)
                             . (.add last-day java.util.Calendar/MONTH 1)
                             . (.add last-day java.util.Calendar/DAY_OF_MONTH -1)]
                        (java.util.Date. (+ (.getTime (java.util.Date. (+ (.getTime start-date) (* 7 (- target-weekday (.get (.get last-day java.util.Calendar/DAY_OF_WEEK) 1)))))))
                                            (- (.get (.get last-day java.util.Calendar/DAY_OF_MONTH) 1)
                                               (.get (.get last-day java.util.Calendar/DAY_OF_WEEK) 1)))))
      (= week "teenth") (let [teenth-date (java.util.Date. (+ (.getTime start-date) (* 7 (- target-weekday (.get (.get first-day java.util.Calendar/DAY_OF_WEEK) 1))))))]
                        (if (< (.get (.get teenth-date java.util.Calendar/DAY_OF_MONTH) 1) 13)
                          (java.util.Date. (+ (.getTime teenth-date) 7))
                          teenth-date))))))