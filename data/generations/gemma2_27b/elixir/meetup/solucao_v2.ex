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
    start_date = Date.new!(year, month, 1)
    weekday_num = Date.day_of_week(start_date) - 1
    days_to_first_weekday = (weekday - weekday_num) |> rem(7)

    case schedule do
      :first -> start_date + days_to_first_weekday
      :second -> start_date + days_to_first_weekday + 7
      :third -> start_date + days_to_first_weekday + 14
      :fourth -> start_date + days_to_first_weekday + 21
      :last ->
        last_day = Date.last_day_of_the_month(start_date)
        last_weekday = Date.day_of_week(last_day) - 1
        days_to_last_weekday = (weekday - last_weekday) |> rem(7)
        last_day - days_to_last_weekday
      :teenth ->
        start_date + days_to_first_weekday + 13
    end
  end
end