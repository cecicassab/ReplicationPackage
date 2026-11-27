defmodule Meetup do
  @moduledoc """
  Calculate meetup dates.
  """

  @type weekday ::
          :monday
          | :tuesday
          | :wednesday
          | :thursday
          | :friday
          | :saturday
          | :sunday

  @type schedule :: :first | :second | :third | :fourth | :last | :teenth

  @doc """
  Calculate a meetup date.

  The schedule is in which week (1..4, last or "teenth") the meetup date should
  fall.
  """
  @spec meetup(pos_integer, pos_integer, weekday, schedule) :: Date.t()
  def meetup(year, month, weekday, schedule) do
    # Convert the weekday to its corresponding integer
    weekday_num = case weekday do
      :monday -> 1
      :tuesday -> 2
      :wednesday -> 3
      :thursday -> 4
      :friday -> 5
      :saturday -> 6
      :sunday -> 7
    end

    # Get the number of days in the month
    days_in_month = Date.days_in_month(year, month)

    # Collect all dates in the month that match the weekday
    dates = []
    for day <- 1..days_in_month do
      date = Date.new!(year, month, day)
      if Date.weekday(date) == weekday_num do
        dates = [date | dates]
      end
    end

    # Reverse to get dates in chronological order
    dates = Enum.reverse(dates)

    # Determine the correct date based on the schedule
    case schedule do
      :first -> List.first(dates)
      :second -> Enum.at(dates, 1)
      :third -> Enum.at(dates, 2)
      :fourth -> Enum.at(dates, 3)
      :last -> List.last(dates)
      :teenth ->
        Enum.find(dates, fn d -> d.day >= 13 and d.day <= 19 end)
    end
  end
end