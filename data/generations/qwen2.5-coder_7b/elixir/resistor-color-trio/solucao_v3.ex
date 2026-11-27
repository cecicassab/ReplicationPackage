defmodule ResistorColorTrio do
  @doc """
  Calculate the resistance value in ohms from resistor colors
  """
  @spec label(colors :: [atom]) :: {number, :ohms | :kiloohms | :megaohms | :gigaohms}
  def label([color1, color2, color3]) do
    value = (get_value(color1) * 10 + get_value(color2)) * :math.pow(10, get_value(color3)) |> round()
    case value do
      value when value >= 1_000_000_000 -> {value / 1_000_000_000, :gigaohms}
      value when value >= 1_000_000 -> {value / 1_000_000, :megaohms}
      value when value >= 1_000 -> {value / 1_000, :kiloohms}
      _ -> {value, :ohms}
    end
  end

  defp get_value(:black), do: 0
  defp get_value(:brown), do: 1
  defp get_value(:red), do: 2
  defp get_value(:orange), do: 3
  defp get_value(:yellow), do: 4
  defp get_value(:green), do: 5
  defp get_value(:blue), do: 6
  defp get_value(:violet), do: 7
  defp get_value(:grey), do: 8
  defp get_value(:white), do: 9
end