defmodule ResistorColorTrio do
  @doc """
  Calculate the resistance value in ohms from resistor colors
  """
  @spec label(colors :: [atom]) :: {number, :ohms | :kiloohms | :megaohms | :gigaohms}
  def label(colors) do
    {value, zeros} = Enum.map_reduce(colors, 0, &translate/2)
    ohms = value * 10 ** zeros
    cond do
      ohms > 1_000_000_000 -> {ohms / 1_000_000_000, :gigaohms}
      ohms > 1_000_000 -> {ohms / 1_000_000, :megaohms}
      ohms > 1_000 -> {ohms / 1_000, :kiloohms}
      true -> {ohms, :ohms}
    end
  end

  defp translate(:black, acc), do: {0, acc}
  defp translate(:brown, acc), do: {1, acc}
  defp translate(:red, acc), do: {2, acc}
  defp translate(:orange, acc), do: {3, acc}
  defp translate(:yellow, acc), do: {4, acc}
  defp translate(:green, acc), do: {5, acc}
  defp translate(:blue, acc), do: {6, acc}
  defp translate(:violet, acc), do: {7, acc}
  defp translate(:grey, acc), do: {8, acc}
  defp translate(:white, acc), do: {9, acc}
  defp translate(_, acc), do: {1, acc + 1}
end