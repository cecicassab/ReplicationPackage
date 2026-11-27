(ns meetup)

(defn meetup [month year weekday week]
  (let [first-day-of-month (java.time.LocalDate/of year month 1)
        adjusted-day-of-week (mod (.get first-day-of-month) -1)
        adjusted-day-of-month (if (= week "teenth") 13 1)
        target-day-of-week (.get (java.time.DayOfWeek/valueOf (clojure.string/upper-case (name weekday))))
        days-to-add (mod (- target-day-of-week adjusted-day-of-week) 7)
        target-day-of-month (+ adjusted-day-of-month days-to-add)
        target-date (java.time.LocalDate/of year month target-day-of-month)
        last-day-of-month (.lengthOfMonth (java.time.LocalDate/of year month))
        target-date (if (and (= week "last") (> target-day-of-month last-day-of-month)) (- last-day-of-month 7) target-day-of-month)]
    (str target-date ", " year ", " (.name (java.time.Month/of month)))))