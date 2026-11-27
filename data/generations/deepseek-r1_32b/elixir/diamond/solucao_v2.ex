defmodule Diamond do
  @doc """
  Given a letter, it prints a diamond starting with 'A',
  with the supplied letter at the widest point.
  """
  @spec build_shape(char) :: String.t()
  def build_shape(letter) do
    n = letter - ?A + 1
    width = 2 * n - 1
    rows = 2 * n - 1
    Enum.map(0..rows-1, fn i ->
      d = min(i, (rows - 1) - i)
      current_char = ?A + d
      positions = [n-1 - d, n-1 + d]
      row = List.duplicate(' ', width)
      if d == 0 do
        List.replace_at(row, n-1, current_char)
      else
        Enum.reduce(positions, row, fn pos, acc ->
          List.replace_at(acc, pos, current_char)
        end)
      end
    end) |> Enum.map(&Enum.join/1) |> Enum.join("\n")
  end
end