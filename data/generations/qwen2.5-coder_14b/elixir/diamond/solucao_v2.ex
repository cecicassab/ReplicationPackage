defmodule Diamond do
  @doc """
  Given a letter, it prints a diamond starting with 'A',
  with the supplied letter at the widest point.
  """
  @spec build_shape(char) :: String.t()
  def build_shape(letter) do
    letter
    |> get_diamond_rows()
    |> Enum.join("\n")
  end

  defp get_diamond_rows(letter) do
    max_index = letter - ?A
    rows = for i <- 0..max_index, do: get_row(i, max_index)
    rows ++ Enum.reverse(Enum.drop(rows, 1))
  end

  defp get_row(index, max_index) do
    letter = ?A + index
    padding = max_index - index
    spaces = String.duplicate(" ", padding)
    "#{spaces}#{<<letter>>}#{String.duplicate(" ", 2 * index)}#{<<letter>>}#{spaces}\n"
  end
end