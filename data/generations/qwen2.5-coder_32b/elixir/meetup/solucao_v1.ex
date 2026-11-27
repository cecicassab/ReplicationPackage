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
    matching_days = Enum.filter(days_in_month, &Date.day_of_week(&1) == weekday_to_number(weekday))

    case schedule do
      :first -> Enum.at(matching_days, 0)
      :second -> Enum.at(matching_days, 1)
      :third -> Enum.at(matching_days, 2)
      :fourth -> Enum.at(matching_days, 3)
      :last -> List.last(matching_days)
      :teenth -> Enum.find(matching_days, &(&1.day >= 13 and &1.day <= 19))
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