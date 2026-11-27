(ns meetup
  (:import (java.time LocalDate DayOfWeek)))

(defn meetup [month year weekday week]
  (let [target-day (case weekday
                     "Monday" DayOfWeek/MONDAY
                     "Tuesday" DayOfWeek/TUESDAY
                     "Wednesday" DayOfWeek/WEDNESDAY
                     "Thursday" DayOfWeek/THURSDAY
                     "Friday" DayOfWeek/FRIDAY
                     "Saturday" DayOfWeek/SATURDAY
                     "Sunday" DayOfWeek/SUNDAY)
        first-day (LocalDate/of year month 1)
        last-day (LocalDate/of year month (Integer/valueOf (.lengthOfMonth first-day)))
        dates (loop [current first-day, result []]
                (if (not (.isAfter current last-day))
                  (if (= (.getDayOfWeek current) target-day)
                    (recur (.plusDays current 1) (conj result current))
                    (recur (.plusDays current 1) result))
                  result))]
    (case week
      "first" (first dates)
      "second" (second dates)
      "third" (third dates)
      "fourth" (fourth dates)
      "last" (last dates)
      "teenth" (->> dates
                   (filter (fn [d] (<= 13 (.getDay d) 19)))
                   first))))