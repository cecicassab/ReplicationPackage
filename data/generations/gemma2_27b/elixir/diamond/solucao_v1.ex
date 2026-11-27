defmodule Diamond do
  @doc """
  Given a letter, it prints a diamond starting with 'A',
  with the supplied letter at the widest point.
  """
  @spec build_shape(char) :: String.t()
  def build_shape(letter) do
    letter_position = letter - ?A + 1
    rows = Enum.to_list(1..letter_position * 2 - 1)

    rows
    |> Enum.map(fn row ->
      distance_from_center = abs(row - letter_position)
      letter_in_row = ?A + distance_from_center
      spaces = String.duplicate(" ", distance_from_center)
      if row <= letter_position do
        "#{spaces}#{String.duplicate(letter_in_row, 2 * (letter_position - distance_from_center) - 1)}#{spaces}"
      else
        "#{spaces}#{String.duplicate(letter_in_row, 2 * (letter_position - distance_from_center) - 1)}#{spaces}"
      end
    end)
    |> Enum.join("\n")
  end
end