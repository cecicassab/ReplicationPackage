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
    days_in_month = Date.days_in_month(first_day)
    teenth_days = 13..19

    dates =
      1..days_in_month
      |> Enum.map(&Date.new!(year, month, &1))
      |> Enum.filter(&match?(%Date{day_of_week: day}, &1) when day == weekday_to_day(&1, weekday))

    case schedule do
      :first -> Enum.at(dates, 0)
      :second -> Enum.at(dates, 1)
      :third -> Enum.at(dates, 2)
      :fourth -> Enum.at(dates, 3)
      :last -> List.last(dates)
      :teenth -> Enum.find(dates, &(&1.day in teenth_days))
    end
  end

  defp weekday_to_day(%Date{day_of_week: day}, :monday), do: 1
  defp weekday_to_day(%Date{day_of_week: day}, :tuesday), do: 2
  defp weekday_to_day(%Date{day_of_week: day}, :wednesday), do: 3
  defp weekday_to_day(%Date{day_of_week: day}, :thursday), do: 4
  defp weekday_to_day(%Date{day_of_week: day}, :friday), do: 5
  defp weekday_to_day(%Date{day_of_week: day}, :saturday), do: 6
  defp weekday_to_day(%Date{day_of_week: day}, :sunday), do: 7
end