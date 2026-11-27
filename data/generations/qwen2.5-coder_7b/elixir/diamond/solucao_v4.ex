defmodule Diamond do
  @doc """
  Given a letter, it prints a diamond starting with 'A',
  with the supplied letter at the widest point.
  """
  @spec build_shape(char) :: String.t()
  def build_shape(letter) do
    letter_code = :binary.first(letter)
    max_width = 2 * (letter_code - ?A) + 1
    rows = for i <- 0..max_width do
      row_width = if i <= div(max_width, 2), do: i, else: max_width - i
      spaces = String.duplicate("·", div(max_width - row_width, 2))
      letter_row = String.duplicate(<<letter_code + i>>, 2)
      spaces <> letter_row <> spaces
    end
    Enum.join(rows, "\n")
  end
end