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
    first_weekday = first_day |> Date.day_of_week() |> normalize_weekday()

    cond do
      schedule == :teenth ->
        calculate_teenth(year, month, weekday)

      schedule == :last ->
        calculate_last(year, month, weekday, first_weekday)

      true ->
        calculate_nth(year, month, weekday, first_weekday, schedule)
    end
  end

  defp calculate_teenth(year, month, weekday) do
    Enum.find(13..19, fn day ->
      Date.new!(year, month, day) |> Date.day_of_week() |> normalize_weekday() == weekday
    end)
    |> Date.new!(year, month, &1)
  end

  defp calculate_last(year, month, weekday, first_weekday) do
    last_day = Date.last_day_of_month(year, month)

    last_weekday =
      case weekday >= first_weekday do
        true -> weekday - 7
        false -> weekday
      end

    Enum.find(last_day - 7..last_day, fn day ->
      Date.new!(year, month, day) |> Date.day_of_week() |> normalize_weekday() == last_weekday
    end)
    |> Date.new!(year, month, &1)
  end

  defp calculate_nth(year, month, weekday, first_weekday, schedule) do
    offset =
      case weekday >= first_weekday do
        true -> weekday - first_weekday
        false -> weekday + 7 - first_weekday
      end

    day = 7 * (schedule - 1) + offset + 1

    Date.new!(year, month, day)
  end

  defp normalize_weekday(7), do: 0
  defp normalize_weekday(n), do: n
end