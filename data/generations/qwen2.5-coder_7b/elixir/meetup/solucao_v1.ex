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
    first_day = Date.new!(year, month, 1)
    last_day = Date.new!(year, month, :calendar.last_day_of_the_month(year, month))
    days_in_month = last_day.day

    case schedule do
      :first ->
        find_day(first_day, weekday)

      :second ->
        find_day(Date.add(first_day, 7), weekday)

      :third ->
        find_day(Date.add(first_day, 14), weekday)

      :fourth ->
        find_day(Date.add(first_day, 21), weekday)

      :last ->
        find_day(Date.add(last_day, -6), weekday)

      :teenth ->
        teenth_day = Enum.find(13..days_in_month, fn day -> 
          Date.day_of_week(Date.new!(year, month, day)) == weekday 
        end)
        Date.new!(year, month, teenth_day)
    end
  end

  defp find_day(start_date, weekday) do
    Enum.find(start_date..Date.add(start_date, 6), fn day -> 
      Date.day_of_week(day) == weekday 
    end)
  end
end