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
    last_day = Date.new!(year, month, :calendar.month_range(year, month) |> elem(1))
    days_in_week = 7

    Enum.find(first_day..last_day, fn day ->
      day |> Date.day_of_week() == weekday_to_number(weekday) and
        schedule_to_weekday(day, schedule) == weekday_to_number(weekday)
    end)
  end

  defp weekday_to_number(:monday), do: 1
  defp weekday_to_number(:tuesday), do: 2
  defp weekday_to_number(:wednesday), do: 3
  defp weekday_to_number(:thursday), do: 4
  defp weekday_to_number(:friday), do: 5
  defp weekday_to_number(:saturday), do: 6
  defp weekday_to_number(:sunday), do: 7

  defp schedule_to_weekday(day, :first), do: rem(Date.day(day) - 1, days_in_week) == 0
  defp schedule_to_weekday(day, :second), do: rem(Date.day(day) - 1, days_in_week) == days_in_week - 1
  defp schedule_to_weekday(day, :third), do: rem(Date.day(day) - 1, days_in_week) == 2 * days_in_week - 2
  defp schedule_to_weekday(day, :fourth), do: rem(Date.day(day) - 1, days_in_week) == 3 * days_in_week - 3
  defp schedule_to_weekday(day, :last), do: rem(Date.day(day) - 1, days_in_week) == days_in_week - 1
  defp schedule_to_weekday(day, :teenth), do: rem(Date.day(day) - 1, days_in_week) >= 12 and rem(Date.day(day) - 1, days_in_week) <= 18
end