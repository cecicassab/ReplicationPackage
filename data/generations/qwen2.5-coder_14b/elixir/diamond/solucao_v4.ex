defmodule Diamond do
  @doc """
  Given a letter, it prints a diamond starting with 'A',
  with the supplied letter at the widest point.
  """
  @spec build_shape(char) :: String.t()
  def build_shape(letter) do
    letter
    |> char_to_index()
    |> generate_diamond()
    |> Enum.join("\n")
  end

  defp char_to_index(char), do: char - ?A

  defp generate_diamond(n) do
    Enum.concat(
      Enum.map(0..n, &row(&1, n)),
      Enum.map((n-1)..1, &row(&1, n))
    )
  end

  defp row(i, n) do
    spaces = String.duplicate(" ", n - i)
    chars = String.duplicate(<<i + ?A>>, 1)
    "#{spaces}#{chars}#{String.reverse(spaces)}\n"
  end
end