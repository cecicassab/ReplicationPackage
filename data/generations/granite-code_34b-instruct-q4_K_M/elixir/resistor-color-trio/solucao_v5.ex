defmodule ResistorColorTrio do
  @doc """
  Calculate the resistance value in ohms from resistor colors
  """
  @spec label(colors :: [atom]) :: {number, :ohms | :kiloohms | :megaohms | :gigaohms}
  def label(colors) do
    {value, zeros} = Enum.reduce(colors, {0, 0}, fn color, {value, zeros} ->
      {value * 10 + color_to_value(color), zeros + 1}
    end)
    {value * 10**zeros, unit(zeros)}
  end

  defp color_to_value(:black), do: 0
  defp color_to_value(:brown), do: 1
  defp color_to_value(:red), do: 2
  defp color_to_value(:orange), do: 3
  defp color_to_value(:yellow), do: 4
  defp color_to_value(:green), do: 5
  defp color_to_value(:blue), do: 6
  defp color_to_value(:violet), do: 7
  defp color_to_value(:grey), do: 8
  defp color_to_value(:white), do: 9

  defp unit(0), do: :ohms
  defp unit(3), do: :kiloohms
  defp unit(6), do: :megaohms
  defp unit(9), do: :gigaohms
end