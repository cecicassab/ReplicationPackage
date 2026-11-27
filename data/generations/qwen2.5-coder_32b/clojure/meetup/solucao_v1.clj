(ns meetup)

(defn meetup [year month weekday week]
  (let [days-in-month (java.time.YearMonth/of year month)
        first-day (java.time.LocalDate/of year month 1)
        last-day (.atEndOfMonth days-in-month)
        weekdays {0 :monday 1 :tuesday 2 :wednesday 3 4 :thursday 5 :friday 6}
        target-weekday (weekdays weekday)
        teenth-days (filter #(<= 13 % 19) (range 1 (.getDayOfMonth last-day)))
        find-day (fn [week]
                   (cond
                     (= week :teenth) (some #(let [day (.withDayOfMonth first-day %)]
                                             (when (= (.getDayOfWeek day) (java.time.DayOfWeek/of (inc target-weekday)))
                                               day))
                                           teenth-days)
                     (= week :last) (loop [day last-day]
                                      (if (= (.getDayOfWeek day) (java.time.DayOfWeek/of (inc target-weekday)))
                                        day
                                        (recur (.minusDays day 1))))
                     :else (loop [day first-day week-count 0]
                             (if (= (.getDayOfWeek day) (java.time.DayOfWeek/of (inc target-weekday)))
                               (if (= week-count (dec (case week
                                                        :first 0
                                                        :second 1
                                                        :third 2
                                                        :fourth 3)))
                                 day
                                 (recur (.plusWeeks day 1) (inc week-count)))
                               (recur (.plusDays day 1) week-count))))]
    find-day week))