defmodule ResistorColorTrio do
  @doc """
  Calculate the resistance value in ohms from resistor colors
  """
  @spec label(colors :: [atom]) :: {number, :ohms | :kiloohms | :megaohms | :gigaohms}
  def label([first, second, third]) do
    value = (color_value(first) * 10 + color_value(second)) * :math.pow(10, color_value(third))
    {format_value(value), unit(value)}
  end

  defp color_value(color) do
    case color do
      :black -> 0
      :brown -> 1
      :red -> 2
      :orange -> 3
      :yellow -> 4
      :green -> 5
      :blue -> 6
      :violet -> 7
      :grey -> 8
      :white -> 9
    end
  end

  defp format_value(value) when value < 1000, do: trunc(value)
  defp format_value(value) when value < 1_000_000, do: trunc(value / 1000)
  defp format_value(value) when value < 1_000_000_000, do: trunc(value / 1_000_000)
  defp format_value(value), do: trunc(value / 1_000_000_000)

  defp unit(value) when value < 1000, do: :ohms
  defp unit(value) when value < 1_000_000, do: :kiloohms
  defp unit(value) when value < 1_000_000_000, do: :megaohms
  defp unit(_), do: :gigaohms
end