defmodule MeetupDate do
  def meetup_date(year, month, weekday, schedule) do
    weekday_number = weekday_to_number(weekday)
    if schedule == :teenth do
      for day in 13..19 do
        try do
          date = Date.new(year, month, day)
          if Date.day_of_week(date) == weekday_number do
            return date
          end
        rescue
          _ -> nil
        end
      end
      nil
    else
      last_day = Date.end_of_month(year, month)
      dates = []
      for day in 1..last_day do
        try do
          date = Date.new(year, month, day)
          if Date.day_of_week(date) == weekday_number do
            dates = [date | dates]
          end
        rescue
          _ -> nil
        end
      end
      dates = Enum.reverse(dates)
      case schedule do
        :first -> Enum.at(dates, 0)
        :second -> Enum.at(dates, 1)
        :third -> Enum.at(dates, 2)
        :fourth -> Enum.at(dates, 3)
        :last -> Enum.at(dates, -1)
      end
    end
  end

  defp weekday_to_number(weekday) do
    case weekday do
      :monday -> 1
      :tuesday -> 2
      :wednesday -> 3
      :thursday -> 4
      :friday -> 5
      :saturday -> 6
      :sunday -> 7
    end
  end
end