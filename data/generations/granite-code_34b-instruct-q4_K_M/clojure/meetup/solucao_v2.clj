(ns meetup)

(defn meetup [month year weekday week]
  (let [start-date (java.time.LocalDate/of year month 1)
        adjusted-date (case weekday
                        :sunday (.with (java.time.temporal.TemporalAdjusters/previous java.time.DayOfWeek/SUNDAY))
                        :monday (.with (java.time.temporal.TemporalAdjusters/previous java.time.DayOfWeek/MONDAY))
                        :tuesday (.with (java.time.temporal.TemporalAdjusters/previous java.time.DayOfWeek/TUESDAY))
                        :wednesday (.with (java.time.temporal.TemporalAdjusters/previous java.time.DayOfWeek/WEDNESDAY))
                        :thursday (.with (java.time.temporal.TemporalAdjusters/previous java.time.DayOfWeek/THURSDAY))
                        :friday (.with (java.time.temporal.TemporalAdjusters/previous java.time.DayOfWeek/FRIDAY))
                        :saturday (.with (java.time.temporal.TemporalAdjusters/previous java.time.DayOfWeek/SATURDAY)))]
    (case week
      :first (.with adjusted-date (.with (java.time.temporal.TemporalAdjusters/next java.time.DayOfWeek/MONDAY)))
      :second (.with adjusted-date (.with (java.time.temporal.TemporalAdjusters/next java.time.DayOfWeek/MONDAY) 2))
      :third (.with adjusted-date (.with (java.time.temporal.TemporalAdjusters/next java.time.DayOfWeek/MONDAY) 3))
      :fourth (.with adjusted-date (.with (java.time.temporal.TemporalAdjusters/next java.time.DayOfWeek/MONDAY) 4))
      :last (.with adjusted-date (.with (java.time.temporal.TemporalAdjusters/next java.time.DayOfWeek/MONDAY) 4))
      :teenth (.with adjusted-date (.with (java.time.temporal.TemporalAdjusters/next java.time.DayOfWeek/MONDAY) 13)))))