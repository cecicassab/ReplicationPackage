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
    days_in_month = :calendar.days_in_month(year, month)
    first_day = :calendar.day_of_week({year, month, 1})

    Enum.find(1..days_in_month, fn day ->
      day_of_week = :calendar.day_of_week({year, month, day})
      day_of_week == weekday and (schedule == :teenth and day >= 13 and day <= 19 or Enum.member?(schedule, day))
    end)
    |> Date.new!(month, year)
  end
end