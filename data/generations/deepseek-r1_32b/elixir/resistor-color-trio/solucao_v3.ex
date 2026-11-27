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

    [color1, color2, color3] = colors

    digit1 = color_map[color1]
    digit2 = color_map[color2]
    digit3 = color_map[color3]

    main_value = digit1 * 10 + digit2
    multiplier = digit3

    total_ohms = main_value * (10 ** multiplier)

    divisor = case total_ohms do
      _ when total_ohms >= 1_000_000_000 -> 1_000_000_000
      _ when total_ohms >= 1_000_000 -> 1_000_000
      _ when total_ohms >= 1_000 -> 1_000
      _ -> 1
    end

    unit = case divisor do
      1_000_000_000 -> :gigaohms
      1_000_000 -> :megaohms
      1_000 -> :kiloohms
      1 -> :ohms
    end

    value = total_ohms / divisor

    if value == Float.floor(value) do
      value = value |> Float.floor |> Integer
    end

    {value, unit}
  end
end