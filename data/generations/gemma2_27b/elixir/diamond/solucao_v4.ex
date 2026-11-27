defmodule Diamond do
  @doc """
  Given a letter, it prints a diamond starting with 'A',
  with the supplied letter at the widest point.
  """
  @spec build_shape(char) :: String.t()
  def build_shape(letter) do
    letter_position = letter - ?A + 1
    rows = for i <- 1..letter_position * 2 - 1 do
      row_letter = :binary.first(<<letter>>, 1)
      row_letter = if i <= letter_position, do: :binary.first(<<?A + (i - 1)>>, 1), else: :binary.first(<<letter - (i - letter_position)>>, 1)
      spaces = String.duplicate("·", abs(letter_position - i))
      "#{spaces}#{row_letter}#{spaces}"
    end
    Enum.join(rows, "\n")
  end
end