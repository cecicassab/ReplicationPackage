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

    [c1, c2, c3] = colors

    main_value = color_map[c1] * 10 + color_map[c2]
    multiplier = color_map[c3]
    total_ohms = main_value * (10 ** multiplier)

    giga = 1000000000
    mega = 1000000
    kilo = 1000

    if total_ohms >= giga and rem(total_ohms, giga) == 0 do
      {div(total_ohms, giga), :gigaohms}
    elsif total_ohms >= mega and rem(total_ohms, mega) == 0 do
      {div(total_ohms, mega), :megaohms}
    elsif total_ohms >= kilo and rem(total_ohms, kilo) == 0 do
      {div(total_ohms, kilo), :kiloohms}
    else
      {total_ohms, :ohms}
    end
  end
end