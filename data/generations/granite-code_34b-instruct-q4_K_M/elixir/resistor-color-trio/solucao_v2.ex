defmodule ResistorColorTrio do
  @doc """
  Calculate the resistance value in ohms from resistor colors
  """
  @spec label(colors :: [atom]) :: {number, :ohms | :kiloohms | :megaohms | :gigaohms}
  def label(colors) do
    {value, zeros} = Enum.reduce(colors, {0, 0}, fn color, {value, zeros} ->
      value = value * 10 + Map.get(color_codes(), color)
      {value, zeros + 1}
    end)
    ohms = value * 10 |> round()
    case ohms do
      ohms when ohms < 1000 -> {ohms, :ohms}
      ohms when ohms < 1000000 -> {ohms / 1000, :kiloohms}
      ohms when ohms < 1000000000 -> {ohms / 1000000, :megaohms}
      ohms -> {ohms / 1000000000, :gigaohms}
    end
  end

  defp color_codes do
    %{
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
  end
end