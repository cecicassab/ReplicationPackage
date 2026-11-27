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

    [first, second, third] = colors
    value = color_map[first] * 10 + color_map[second]
    multiplier = :math.pow(10, color_map[third])
    total_value = round(value * multiplier)

    case total_value do
      v when v < 1000 -> {v, :ohms}
      v when v < 1_000_000 -> {div(v, 1000), :kiloohms}
      v when v < 1_000_000_000 -> {div(v, 1_000_000), :megaohms}
      _ -> {div(total_value, 1_000_000_000), :gigaohms}
    end
  end
end