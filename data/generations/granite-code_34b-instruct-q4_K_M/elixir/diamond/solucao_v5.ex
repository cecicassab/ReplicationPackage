defmodule Diamond do
  @doc """
  Given a letter, it prints a diamond starting with 'A',
  with the supplied letter at the widest point.
  """
  @spec build_shape(char) :: String.t()
  def build_shape(letter) do
    first = ?A
    last = ?A + letter - 1
    Enum.map_join(first..last, "\n", fn
      char when char in first..(first + letter - 1) ->
        " " <> String.duplicate(char, char - first + 1) <> " " <> String.duplicate(char, letter - (char - first))
      char ->
        String.duplicate(char, letter * 2 - 1)
    end)
  end
end