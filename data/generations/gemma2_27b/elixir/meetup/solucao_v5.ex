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
    days_to_add = (Enum.find_index(@weekday_order, &(&1 == weekday)) - weekday_num + 7) % 7
    Date.add(start_date, days_to_add)
  end

  defp find_nth_weekday(start_date, weekday, n, weekday_num) do
    days_to_add = (Enum.find_index(@weekday_order, &(&1 == weekday)) - weekday_num + 7) % 7
    days_to_add += 7 * (n - 1)
    Date.add(start_date, days_to_add)
  end

  defp find_last_weekday(start_date, weekday) do
    last_day = Date.last_day_of_the_month(start_date)
    weekday_num = Date.day_of_week(last_day)
    days_to_subtract = (weekday_num - Enum.find_index(@weekday_order, &(&1 == weekday))) % 7

    Date.add(last_day, -days_to_subtract)
  end

  defp find_teenth_weekday(start_date, weekday) do
    teenth_start = Date.add(start_date, 12)
    teenth_weekday = Date.day_of_week(teenth_start)
    days_to_add = (Enum.find_index(@weekday_order, &(&1 == weekday)) - teenth_weekday + 7) % 7

    Date.add(teenth_start, days_to_add)
  end

  @weekday_order [:monday, :tuesday, :wednesday, :thursday, :friday, :saturday, :sunday]
end