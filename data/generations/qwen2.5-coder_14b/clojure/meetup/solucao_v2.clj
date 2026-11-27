(ns meetup)

(defn meetup [year month weekday week]
  (let [days-in-month (java.time.YearMonth/of year month).lengthOfMonth
        teenth-days (range 13 20)
        days (range 1 (inc days-in-month))
        day-of-week (java.time.DayOfWeek/valueOf (clojure.string/capitalize weekday))
        matching-days (filter #(= day-of-week (.getDayOfWeek (java.time.LocalDate/of year month %))) days)
        teenth-matching-days (filter teenth-days matching-days)]
    (case week
      :teenth (first teenth-matching-days)
      :first (first matching-days)
      :second (second matching-days)
      :third (nth matching-days 2)
      :fourth (nth matching-days 3)
      :last (last matching-days))))