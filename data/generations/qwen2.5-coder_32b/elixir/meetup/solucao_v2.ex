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
    days_in_month = Date.range(~D[#{year}-#{month}-01], Date.new!(year, month, :end_of_month))
    weekdays = Enum.filter(days_in_month, &Date.day_of_week/1)

    case schedule do
      :first -> Enum.find(weekdays, &(&1 |> Date.day_of_week() == weekday_to_number(weekday)))
      :second -> Enum.find(weekdays, 14, &(&1 |> Date.day_of_week() == weekday_to_number(weekday)))
      :third -> Enum.find(weekdays, 21, &(&1 |> Date.day_of_week() == weekday_to_number(weekday)))
      :fourth -> Enum.find(weekdays, 28, &(&1 |> Date.day_of_week() == weekday_to_number(weekday)))
      :last -> Enum.find(weekdays, :last, &(&1 |> Date.day_of_week() == weekday_to_number(weekday)))
      :teenth -> Enum.find(weekdays, &(&1 |> Date.day_of_week() == weekday_to_number(weekday) && &1.day >= 13 && &1.day <= 19))
    end
  end

  defp weekday_to_number(:monday), do: 1
  defp weekday_to_number(:tuesday), do: 2
  defp weekday_to_number(:wednesday), do: 3
  defp weekday_to_number(:thursday), do: 4
  defp weekday_to_number(:friday), do: 5
  defp weekday_to_number(:saturday), do: 6
  defp weekday_to_number(:sunday), do: 7
end