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
    days_in_month = Date.days_in_month(year, month)
    first_day_of_month = Date.new!(year, month, 1)
    first_weekday = Date.day_of_week(first_day_of_month)

    weekday_index = Enum.find_index(~w(monday tuesday wednesday thursday friday saturday sunday)a, &(&1 == weekday)) + 1

    case schedule do
      :first -> find_nth_weekday(1, weekday_index, first_weekday, days_in_month)
      :second -> find_nth_weekday(2, weekday_index, first_weekday, days_in_month)
      :third -> find_nth_weekday(3, weekday_index, first_weekday, days_in_month)
      :fourth -> find_nth_weekday(4, weekday_index, first_weekday, days_in_month)
      :last -> find_last_weekday(weekday_index, first_weekday, days_in_month)
      :teenth -> find_teenth_weekday(weekday_index, first_weekday)
    end
  end

  defp find_nth_weekday(n, weekday_index, first_weekday, days_in_month) do
    offset = (weekday_index - first_weekday + 7) |> rem(7)
    day = (n - 1) * 7 + offset + 1
    if day > days_in_month do
      nil
    else
      Date.new!(year, month, day)
    end
  end

  defp find_last_weekday(weekday_index, first_weekday, days_in_month) do
    offset = (weekday_index - first_weekday + 7) |> rem(7)
    day = days_in_month - (days_in_month - offset) |> rem(7)
    Date.new!(year, month, days_in_month - day)
  end

  defp find_teenth_weekday(weekday_index, first_weekday) do
    offset = (weekday_index - first_weekday + 7) |> rem(7)
    day = 13 - (13 - offset) |> rem(7)
    Date.new!(year, month, day + 12)
  end
end