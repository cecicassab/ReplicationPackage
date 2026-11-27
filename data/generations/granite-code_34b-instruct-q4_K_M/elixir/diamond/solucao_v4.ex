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
    |> Enum.map(&build_row_pair/1)
    |> Enum.reverse
    |> Enum.map(&Tuple.to_list/1)
    |> Enum.map(&Enum.join/1)
    |> Enum.join("\n")
  end

  defp build_row(distance) do
    Stream.cycle([?A + distance, ?\s])
    |> Enum.take(2 * distance + 1)
  end

  defp build_row_pair({row, :asc}), do: {row, row}
  defp build_row_pair({row, :desc}), do: {row, Enum.reverse(row)}
end