defmodule Diamond do
  @doc """
  Given a letter, it prints a diamond starting with 'A',
  with the supplied letter at the widest point.
  """
  @spec build_shape(char) :: String.t()
  def build_shape(letter) do
    letter_position = letter - ?A + 1
    diamond_size = 2 * letter_position - 1

    Enum.reduce(1..diamond_size, "", fn row, acc ->
      row_letter = :binary.encode(Enum.at(?A..?Z, abs(letter_position - row)), :utf8)
      spaces = String.duplicate(" ", abs(letter_position - row))
      acc <> spaces <> row_letter <> spaces <> "\n"
    end)
  end
end