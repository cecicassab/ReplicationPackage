defmodule Diamond do
  @doc """
  Given a letter, it prints a diamond starting with 'A',
  with the supplied letter at the widest point.
  """
  @spec build_shape(char) :: String.t()
  def build_shape(letter) do
    letter_index = letter - ?A
    max_width = 2 * letter_index + 1

    Enum.map(0..letter_index, fn i ->
      spaces = String.duplicate("·", max_width - 2 * (i + 1))
      letter = <<?A + i::utf8>>
      String.pad_leading(letter <> spaces <> letter, max_width)
    end)
    |> Enum.concat(Enum.map(0..(letter_index - 1), fn i ->
      spaces = String.duplicate("·", max_width - 2 * (i + 1))
      letter = <<?A + (letter_index - i)::utf8>>
      String.pad_leading(letter <> spaces <> letter, max_width)
    end))
    |> Enum.join("\n")
  end
end