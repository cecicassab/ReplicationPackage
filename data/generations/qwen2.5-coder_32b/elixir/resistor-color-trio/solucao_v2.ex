defmodule ResistorColorTrio do
  @doc """
  Calculate the resistance value in ohms from resistor colors
  """
  @spec label(colors :: [atom]) :: {number, :ohms | :kiloohms | :megaohms | :gigaohms}
  def label(colors) do
    color_map = %{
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

    [first, second, multiplier] = colors
    value = color_map[first] * 10 + color_map[second]
    zeros = color_map[multiplier]
    resistance = value * :math.pow(10, zeros)

    case resistance do
      x when x >= 1_000_000_000 -> {div(x, 1_000_000_000), :gigaohms}
      x when x >= 1_000_000 -> {div(x, 1_000_000), :megaohms}
      x when x >= 1_000 -> {div(x, 1_000), :kiloohms}
      _ -> {resistance, :ohms}
    end
  end
end