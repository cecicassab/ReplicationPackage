(ns meetup)

(defn meetup [year month weekday week]
  (let [days-in-month (java.time.YearMonth/of year month)
        first-day (java.time.LocalDate/of year month 1)
        last-day (.atEndOfMonth days-in-month)
        weekdays {0 :monday 1 :tuesday 2 :wednesday 3 4 :thursday 5 :friday 6 7 :saturday}
        target-weekday (weekdays weekday)
        days (iterate #(.plusDays % 1) first-day)
        matching-days (filter #(= (.getDayOfWeek %) (java.time.DayOfWeek/of (inc target-weekday))) days)
        teenth-days (filter #(<= 13 (.getDayOfMonth %) 19) matching-days)]
    (cond
      (= week :first) (first matching-days)
      (= week :second) (nth matching-days 1)
      (= week :third) (nth matching-days 2)
      (= week :fourth) (nth matching-days 3)
      (= week :last) (last (take-while #(<= % last-day) matching-days))
      (= week :teenth) (first teenth-days))))