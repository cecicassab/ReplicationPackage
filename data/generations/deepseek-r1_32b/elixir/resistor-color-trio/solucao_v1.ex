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
    resistance = main_value * (10 ** multiplier)

    units = [
      {1_000_000_000, :gigaohms},
      {1_000_000, :megaohms},
      {1_000, :kiloohms},
      {1, :ohms}
    ]

    for {factor, unit} <- units do
      if resistance >= factor and rem(resistance, factor) == 0 do
        value = resistance / factor
        return {value, unit}
      end
    end

    {resistance, :ohms}
  end
end