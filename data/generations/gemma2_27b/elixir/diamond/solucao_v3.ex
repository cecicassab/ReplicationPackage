defmodule Diamond do
  @doc """
  Given a letter, it prints a diamond starting with 'A',
  with the supplied letter at the widest point.
  """
  @spec build_shape(char) :: String.t()
  def build_shape(letter) do
    letter_position = letter - ?A + 1
    Enum.reduce(1..letter_position, "", fn row, acc ->
      spaces = String.duplicate(" ", abs(letter_position - row))
      inner_letters = if row <= letter_position, do: String.duplicate(Enum.at(?A..?Z, row - 1), 2 * (row - 1) + 1), else: ""
      acc <> spaces <> inner_letters <> spaces <> "\n"
    end) <> Enum.reduce(1..(letter_position - 1), "", fn row, acc ->
      spaces = String.duplicate(" ", abs(letter_position - row))
      inner_letters = if row <= letter_position, do: String.duplicate(Enum.at(?A..?Z, row - 1), 2 * (row - 1) + 1), else: ""
      acc <> spaces <> inner_letters <> spaces <> "\n"
    end)
  end
end