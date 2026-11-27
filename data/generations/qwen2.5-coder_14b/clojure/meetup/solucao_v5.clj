(ns meetup)

(defn meetup [year month weekday week]
  (let [days-in-month (java.time.YearMonth/of year month).lengthOfMonth
        teenth-days (range 13 20)
        days (range 1 (inc days-in-month))
        day-of-weeks (map #(java.time.LocalDate/of year month %).getDayOfWeek days)
        day-matches (map #(= % weekday) day-of-weeks)
        indices (map-indexed vector day-matches)
        filtered-indices (filter second indices)
        teenth-indices (filter #(contains? teenth-days (inc (first %))) filtered-indices)
        nth-indices (case week
                      :first (take 1 filtered-indices)
                      :second (drop 1 (take 2 filtered-indices))
                      :third (drop 2 (take 3 filtered-indices))
                      :fourth (drop 3 (take 4 filtered-indices))
                      :last (take-last 1 filtered-indices)
                      :teenth teenth-indices)]
    (java.time.LocalDate/of year month (inc (first (first nth-indices))))))