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
    # Generate all days in the given month and year
    first_day = Date.new!(year, month, 1)
    current_day = Date.add(first_day, 31)
    while current_day.month != month do
      current_day = Date.add(current_day, -1)
    end
    last_day = current_day

    days = []
    current = first_day
    while current <= last_day do
      days = [current | days]
      current = Date.add(current, 1)
    end
    days = Enum.reverse(days)

    # Filter dates that match the given weekday
    matching_dates = Enum.filter(days, fn d -> Date.weekday(d) == weekday end)

    # Select the appropriate date based on the schedule
    case schedule do
      :first -> Enum.at(matching_dates, 0)
      :second -> Enum.at(matching_dates, 1)
      :third -> Enum.at(matching_dates, 2)
      :fourth -> Enum.at(matching_dates, 3)
      :last -> List.last(matching_dates)
      :teenth ->
        Enum.find(matching_dates, fn d -> d.day >= 13 and d.day <= 19 end)
    end
  end
end