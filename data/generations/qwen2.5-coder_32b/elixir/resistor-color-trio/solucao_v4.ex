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

    resistance = round(value * multiplier)

    case resistance do
      _ when resistance < 1000 -> {resistance, :ohms}
      _ when resistance < 1_000_000 -> {div(resistance, 1000), :kiloohms}
      _ when resistance < 1_000_000_000 -> {div(resistance, 1_000_000), :megaohms}
      _ -> {div(resistance, 1_000_000_000), :gigaohms}
    end
  end
end