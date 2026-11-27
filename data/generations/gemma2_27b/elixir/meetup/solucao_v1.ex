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

    # Calculate the day of the month for the first occurrence of the weekday
    first_weekday = (weekday - weekday_num) |> rem(7)

    case schedule do
      :first ->
        Date.add(start_date, first_weekday)

      :second ->
        Date.add(Date.add(start_date, first_weekday), 7)

      :third ->
        Date.add(Date.add(start_date, first_weekday), 14)

      :fourth ->
        Date.add(Date.add(start_date, first_weekday), 21)

      :last ->
        last_day = Date.last_day_of_the_month(start_date)
        last_weekday = Date.day_of_week(last_day)
        Date.add(last_day, (weekday - last_weekday) |> rem(7) |> (fn x -> if x == 0, do: -7, else: x end).())

      :teenth ->
        Date.add(start_date, first_weekday + 13)
    end
  end
end