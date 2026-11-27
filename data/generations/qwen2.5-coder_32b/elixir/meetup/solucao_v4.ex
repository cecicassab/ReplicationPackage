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
    days_in_month = Date.range(~D[#{year}-#{month}-01], Date.new!(year, month, :last))
    |> Enum.filter(&(&1.weekday == weekday))

    case schedule do
      :first -> Enum.at(days_in_month, 0)
      :second -> Enum.at(days_in_month, 1)
      :third -> Enum.at(days_in_month, 2)
      :fourth -> Enum.at(days_in_month, 3)
      :last -> List.last(days_in_month)
      :teenth -> Enum.find(days_in_month, &(&1.day >= 13 and &1.day <= 19))
    end
  end
end