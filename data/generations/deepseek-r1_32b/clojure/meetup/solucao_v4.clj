(ns meetup
  (:import (java.time LocalDate)))

(defn meetup [month year weekday week]
  (let [day-map {"monday" 1, "tuesday" 2, "wednesday" 3, "thursday" 4, "friday" 5, "saturday" 6, "sunday" 7}
        target-day (get day-map (clojure.string/lower-case weekday))]
    (when (nil? target-day)
      (throw (IllegalArgumentException. "Invalid weekday")))
    (let [first-day (LocalDate/of year month 1)
          last-day (LocalDate/of year (if (= month 12) 1 (inc month)) 1).minusDays(1)
          days (range 1 (inc (.getDayOfMonth last-day)))]
      (let [dates (map (fn [d] (LocalDate/of year month d)) days)
            filtered (filter (fn [date] (= target-day (.getDayOfWeek date))) dates)]
        (case week
          "first" (first filtered)
          "second" (second filtered)
          "third" (nth filtered 2)
          "fourth" (nth filtered 3)
          "last" (last filtered)
          "teenth" (first (filter (fn [d] (and (>= (.getDayOfMonth d) 13) (<= (.getDayOfMonth d) 19))) filtered))
          (throw (IllegalArgumentException. "Invalid week")))))))