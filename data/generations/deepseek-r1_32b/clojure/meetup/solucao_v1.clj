(ns meetup
  (:require [java.time :as t]))

(defn meetup [year month weekday week]
  (let [first-day (t/local-date year month 1)
        days-in-month (.lengthOfMonth first-day)
        dates (for [d (range 1 (inc days-in-month))]
                (t/local-date year month d))
        desired-day (case weekday
                      "Monday" t/DayOfWeek/MONDAY
                      "Tuesday" t/DayOfWeek/TUESDAY
                      "Wednesday" t/DayOfWeek/WEDNESDAY
                      "Thursday" t/DayOfWeek/THURSDAY
                      "Friday" t/DayOfWeek/FRIDAY
                      "Saturday" t/DayOfWeek/SATURDAY
                      "Sunday" t/DayOfWeek/SUNDAY)
        candidates (filter #(= desired-day (.getDayOfWeek %)) dates)]
    (case week
      "first" (first candidates)
      "second" (second candidates)
      "third" (third candidates)
      "fourth" (fourth candidates)
      "last" (last candidates)
      "teenth" (->> candidates
                   (filter (fn [date] (<= 13 (.getDayOfMonth date) 19)))
                   first))))