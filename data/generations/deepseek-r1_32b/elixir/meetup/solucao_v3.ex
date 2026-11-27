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
    weekday_map = %{
      :monday => 1,
      :tuesday => 2,
      :wednesday => 3,
      :thursday => 4,
      :friday => 5,
      :saturday => 6,
      :sunday => 7
    }

    target_day = Map.get(weekday_map, weekday)

    first_day = Date.new!(year, month, 1)
    last_day = Date.end_of_month(first_day)

    dates_in_month = Date.range(first_day, last_day)

    target_dates = Enum.filter(dates_in_month, fn date ->
      Date.day_of_week(date) == target_day
    end)

    case schedule do
      :first ->
        List.first(target_dates)
      :second ->
        Enum.at(target_dates, 1)
      :third ->
        Enum.at(target_dates, 2)
      :fourth ->
        Enum.at(target_dates, 3)
      :last ->
        List.last(target_dates)
      :teenth ->
        Enum.find(target_dates, fn date ->
          date.day >= 13 and date.day <= 19
        end)
    end
  end
end