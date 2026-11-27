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
    weekdays = Enum.map(1..days_in_month, fn day -> Date.new!(year, month, day) end)
    filtered_weekdays = Enum.filter(weekdays, fn day -> day |> Date.day_of_week() == weekday_to_number(weekday) end)

    case schedule do
      :first -> Enum.at(filtered_weekdays, 0)
      :second -> Enum.at(filtered_weekdays, 1)
      :third -> Enum.at(filtered_weekdays, 2)
      :fourth -> Enum.at(filtered_weekdays, 3)
      :last -> List.last(filtered_weekdays)
      :teenth -> Enum.find(filtered_weekdays, fn day -> day.day >= 13 and day.day <= 19 end)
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