defmodule ResistorColorTrio do
  @doc """
  Calculate the resistance value in ohms from resistor colors
  """
  @spec label(colors :: [atom]) :: {number, :ohms | :kiloohms | :megaohms | :gigaohms}
  def label([first, second, third]) do
    value = (color_value(first) * 10 + color_value(second)) * :math.pow(10, color_value(third))
    {format_value(value), unit(value)}
  end

  defp color_value(:black), do: 0
  defp color_value(:brown), do: 1
  defp color_value(:red), do: 2
  defp color_value(:orange), do: 3
  defp color_value(:yellow), do: 4
  defp color_value(:green), do: 5
  defp color_value(:blue), do: 6
  defp color_value(:violet), do: 7
  defp color_value(:grey), do: 8
  defp color_value(:white), do: 9

  defp format_value(value) when value < 1000, do: trunc(value)
  defp format_value(value) when value < 1_000_000, do: trunc(value / 1000)
  defp format_value(value) when value < 1_000_000_000, do: trunc(value / 1_000_000)
  defp format_value(value), do: trunc(value / 1_000_000_000)

  defp unit(value) when value < 1000, do: :ohms
  defp unit(value) when value < 1_000_000, do: :kiloohms
  defp unit(value) when value < 1_000_000_000, do: :megaohms
  defp unit(_), do: :gigaohms
end