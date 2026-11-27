defmodule Diamond do
  @doc """
  Given a letter, it prints a diamond starting with 'A',
  with the supplied letter at the widest point.
  """
  @spec build_shape(char) :: String.t()
  def build_shape(letter) do
    letter_char = String.first(letter)
    letter_code = :erlang.char_to_list(letter_char) |> List.first
    letter_pos = letter_code - ?A + 1
    size = 2 * letter_pos - 1
    center = (size - 1) / 2
    rows = Enum.map(0..size-1, fn i ->
      level = min(i, size-1 -i)
      row = List.duplicate(32, size)
      if level == 0 do
        row = List.replace_at(row, center, 65 + level)
      else
        pos1 = center - level
        pos2 = center + level
        row = List.replace_at(row, pos1, 65 + level)
        row = List.replace_at(row, pos2, 65 + level)
      end
      row |> Enum.map(&<<&1>>) |> Enum.join
    end)
    Enum.join(rows, "\n")
  end
end