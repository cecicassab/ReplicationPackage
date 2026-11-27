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
      row_letter = :binary.characters_to_list(<<row - letter_position + letter_position>>) |> hd
      spaces = String.duplicate(" ", abs(letter_position - row))
      if row_letter == ?A do
        acc <> spaces <> :binary.encode_unsigned(row_letter) <> spaces <> "\n"
      else
        acc <> spaces <> :binary.encode_unsigned(row_letter) <> spaces <> :binary.encode_unsigned(row_letter) <> spaces <> "\n"
      end
    end)
  end
end