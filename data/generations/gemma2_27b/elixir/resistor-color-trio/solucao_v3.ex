defmodule ResistorColorTrio do
  @doc """
  Calculate the resistance value in ohms from resistor colors
  """
  @spec label(colors :: [atom]) :: {number, :ohms | :kiloohms | :megaohms | :gigaohms}
  def label(colors) do
    color_values = %{
      black: 0,
      brown: 1,
      red: 2,
      orange: 3,
      yellow: 4,
      green: 5,
      blue: 6,
      violet: 7,
      grey: 8,
      white: 9
    }

    first_digit = color_values[Enum.at(colors, 0)]
    second_digit = color_values[Enum.at(colors, 1)]
    multiplier = color_values[Enum.at(colors, 2)]

    resistance = (first_digit * 10 + second_digit) * (10 ** multiplier)

    case resistance do
      r when r < 1000 -> {r, :ohms}
      r when r < 1_000_000 -> {r / 1000, :kiloohms}
      r when r < 1_000_000_000 -> {r / 1_000_000, :megaohms}
      _ -> {resistance / 1_000_000_000, :gigaohms}
    end
  end
end