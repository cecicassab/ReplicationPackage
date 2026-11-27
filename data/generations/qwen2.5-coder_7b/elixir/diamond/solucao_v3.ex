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
      spaces = String.duplicate("·", max_width - 2 * i - 1)
      letter_str = <<?A + i::utf8>>
      String.join([spaces, letter_str, String.duplicate(letter_str, 2), spaces], "")
    end)
    |> Enum.concat(Enum.reverse(Enum.drop(Enum.slice(Enum.to_list(0..letter_index), 1), 1)))
    |> Enum.join("\n")
  end
end