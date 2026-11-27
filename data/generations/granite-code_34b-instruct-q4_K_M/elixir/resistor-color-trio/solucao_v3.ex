defmodule ResistorColorTrio do
  @doc """
  Calculate the resistance value in ohms from resistor colors
  """
  @spec label(colors :: [atom]) :: {number, :ohms | :kiloohms | :megaohms | :gigaohms}
  def label(colors) do
    {value, zeros} = ResistorColorDuo.value(colors)
    {value * 10 ** zeros, :ohms}
  end
end