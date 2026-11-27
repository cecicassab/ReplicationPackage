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

  defp format_value(value) do
    trunc(value)
  end

  defp unit(value) do
    cond do
      value >= 1_000_000_000 -> :gigaohms
      value >= 1_000_000 -> :megaohms
      value >= 1_000 -> :kiloohms
      true -> :ohms
    end
  end
end