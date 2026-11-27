defmodule Diamond do
  @doc """
  Given a letter, it prints a diamond starting with 'A',
  with the supplied letter at the widest point.
  """
  @spec build_shape(char) :: String.t()
  def build_shape(letter) do
    letter
    |> to_charlist
    |> Enum.map(&(&1 - ?A))
    |> Enum.map(&build_row/1)
    |> Enum.reverse
    |> Enum.zip(Stream.cycle([1, -1]))
    |> Enum.reduce([], fn {row, direction}, acc ->
      row
      |> Enum.with_index
      |> Enum.reduce(acc, fn {char, index}, acc ->
        acc ++ build_row_with_direction(char, index, direction)
      end)
    end)
    |> Enum.join("\n")
  end

  defp build_row(index) do
    Enum.map_join(0..index, fn _ -> ?A + index end)
  end

  defp build_row_with_direction(char, index, direction) do
    case direction do
      1 ->
        String.duplicate(" ", index) <> <<char>> <> String.duplicate(" ", index) <> "\n"
      -1 ->
        String.duplicate(" ", index) <> <<char>> <> String.duplicate(" ", index) <> "\n"
    end
  end
end