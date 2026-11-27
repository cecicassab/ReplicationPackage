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
    {:ok, date} = Date.new(year, month, 1)
    first_day_of_month = Date.day_of_week(date)
    days_in_month = Date.days_in(date)

    week_offset = weekday_offset(weekday, first_day_of_month)
    start_day = first_day_of_month + week_offset

    case schedule do
      :first -> Date.add(date, start_day - 1)
      :second -> Date.add(date, start_day + 7 - 1)
      :third -> Date.add(date, start_day + 14 - 1)
      :fourth -> Date.add(date, start_day + 21 - 1)
      :last -> Date.add(date, days_in_month - Date.day_of_week(Date.add(date, days_in_month - 1)) - 1)
      :teenth -> teenth_day(date, days_in_month)
    end
  end

  defp weekday_offset(weekday, first_day_of_month) do
    Enum.find_index([:monday, :tuesday, :wednesday, :thursday, :friday, :saturday, :sunday], fn day -> day == weekday end) - (first_day_of_month - 1)
  end

  defp teenth_day(date, days_in_month) do
    Enum.find(13..days_in_month, fn day -> Date.day_of_week(Date.add(date, day - 1)) == :saturday end)
    |> Date.add(date)
  end
end