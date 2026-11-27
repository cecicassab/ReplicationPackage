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
    Enum.concat(top_half(n), bottom_half(n))
  end

  defp top_half(n) do
    for i <- 0..n do
      row(i, n)
    end
  end

  defp bottom_half(n) do
    for i <- (n-1)..1 do
      row(i, n)
    end
  end

  defp row(i, n) do
    spaces = String.duplicate(" ", n - i)
    letters = String.duplicate(<<i + ?A>>, 1)
    "#{spaces}#{letters}#{String.duplicate(" ", n - i)}"
  end
end