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

    c1_val = color_map[c1]
    c2_val = color_map[c2]
    c3_val = color_map[c3]

    main_value = c1_val * 10 + c2_val
    exponent = c3_val
    total_ohms = main_value * (10 ** exponent)

    if total_ohms >= 1_000_000_000 and rem(total_ohms, 1_000_000_000) == 0 do
      value = div(total_ohms, 1_000_000_000)
      unit = :gigaohms
    elsif total_ohms >= 1_000_000 and rem(total_ohms, 1_000_000) == 0 do
      value = div(total_ohms, 1_000_000)
      unit = :megaohms
    elsif total_ohms >= 1_000 and rem(total_ohms, 1_000) == 0 do
      value = div(total_ohms, 1_000)
      unit = :kiloohms
    else
      value = total_ohms
      unit = :ohms
    end

    {value, unit}
  end
end