defmodule ResistorColorTrio do
  @doc """
  Calculate the resistance value in ohms from resistor colors
  """
  @spec label(colors :: [atom]) :: {number, :ohms | :kiloohms | :megaohms | :gigaohms}
  def label(colors) do
    {ohms, modifier} = ohms(colors)
    {ohms, String.to_atom("#{modifier}ohms")}
  end

  defp ohms([color1, color2, color3]) do
    {first, second} = ResistorColorDuo.label([color1, color2])
    third = ResistorColor.color_code(color3)
    {first * 10 ** third, ""}
  end

  defp ohms([color1, color2, color3, color4]) do
    {first, second} = ResistorColorDuo.label([color1, color2])
    third = ResistorColor.color_code(color3)
    fourth = ResistorColor.color_code(color4)
    {first * 10 ** (third + fourth * 3), "kilo"}
  end

  defp ohms([color1, color2, color3, color4, color5]) do
    {first, second} = ResistorColorDuo.label([color1, color2])
    third = ResistorColor.color_code(color3)
    fourth = ResistorColor.color_code(color4)
    fifth = ResistorColor.color_code(color5)
    {first * 10 ** (third + fourth * 3 + fifth * 6), "mega"}
  end

  defp ohms([color1, color2, color3, color4, color5, color6]) do
    {first, second} = ResistorColorDuo.label([color1, color2])
    third = ResistorColor.color_code(color3)
    fourth = ResistorColor.color_code(color4)
    fifth = ResistorColor.color_code(color5)
    sixth = ResistorColor.color_code(color6)
    {first * 10 ** (third + fourth * 3 + fifth * 6 + sixth * 9), "giga"}
  end
end