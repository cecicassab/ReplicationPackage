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
    weekday_num = Date.day_of_week(start_date)

    case schedule do
      :first ->
        find_first_weekday(start_date, weekday, weekday_num)

      :second ->
        find_nth_weekday(start_date, weekday, 2, weekday_num)

      :third ->
        find_nth_weekday(start_date, weekday, 3, weekday_num)

      :fourth ->
        find_nth_weekday(start_date, weekday, 4, weekday_num)

      :last ->
        find_last_weekday(start_date, weekday)

      :teenth ->
        find_teenth_weekday(start_date, weekday)
    end
  end

  defp find_first_weekday(start_date, weekday, weekday_num) do
    days_to_add = (Enum.find_index(1..7, &(&1 == weekday)) - weekday_num) |> rem(7)
    start_date |> Date.add(days_to_add)
  end

  defp find_nth_weekday(start_date, weekday, n, weekday_num) do
    days_to_add = (Enum.find_index(1..7, &(&1 == weekday)) - weekday_num) |> rem(7)
    start_date = start_date |> Date.add(days_to_add)
    start_date |> Date.add(7 * (n - 1))
  end

  defp find_last_weekday(start_date, weekday) do
    last_day = Date.last_day_of_the_month(start_date)
    days_to_subtract = (Date.day_of_week(last_day) - Enum.find_index(1..7, &(&1 == weekday))) |> rem(7)
    last_day |> Date.add(-days_to_subtract)
  end

  defp find_teenth_weekday(start_date, weekday) do
    start_date |> Date.add(12) |> Date.day_of_week() |> case do
      weekday -> start_date |> Date.add(12)
      _ -> start_date |> Date.add(19)
    end
  end
end