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
    |> Enum.zip(Stream.cycle([:asc, :desc]))
    |> Enum.reduce([], &build_diamond_row/2)
    |> Enum.join("\n")
  end

  defp build_row(index) do
    Enum.map_join(0..index, fn i ->
      letter = ?A + index - i
      letter = if letter > ?Z, do: letter - 26, else: letter
      letter
    end)
  end

  defp build_diamond_row({row, :asc}, acc) do
    [row | acc]
  end

  defp build_diamond_row({row, :desc}, acc) do
    [String.reverse(row) | acc]
  end
end