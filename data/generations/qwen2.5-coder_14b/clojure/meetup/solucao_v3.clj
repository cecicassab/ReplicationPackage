(ns meetup)

(defn meetup [year month weekday week]
  (let [days-in-month (java.time.YearMonth/of year month).lengthOfMonth
        teenth-days (range 13 20)
        days (map #(java.time.LocalDate/of year month %) (range 1 (inc days-in-month)))
        filtered-days (filter #(= (.getDayOfWeek %) (java.time.DayOfWeek/from (java.time.temporal.TemporalAdjusters/firstDayOfWeekInMonth(weekday)))) days)
        result (case week
                 :first (first filtered-days)
                 :second (second filtered-days)
                 :third (nth filtered-days 2)
                 :fourth (nth filtered-days 3)
                 :last (last filtered-days)
                 :teenth (first (filter teenth-days (map #(.getDayOfMonth %) filtered-days))))]
    (.format result java.time.format.DateTimeFormatter/ISO_LOCAL_DATE)))