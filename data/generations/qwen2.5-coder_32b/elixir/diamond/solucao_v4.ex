defmodule Diamond do
  @doc """
  Given a letter, it prints a diamond starting with 'A',
  with the supplied letter at the widest point.
  """
  @spec build_shape(char) :: String.t()
  def build_shape(letter) do
    letter = <<letter::utf8>>
    n = letter |> String.to_charlist() |> hd() - ?A
    rows = diamond_rows(n) ++ Enum.reverse(diamond_rows(n - 1))
    Enum.join(rows, "\n")
  end

  defp diamond_rows(n) do
    0..n
    |> Enum.map(&row(&1, n))
  end

  defp row(i, n) do
    spaces = String.duplicate(" ", n - i)
    letter = <<i + ?A::utf8>>
    if i == 0 do
      spaces <> letter <> spaces
    else
      spaces <> letter <> String.duplicate(" ", 2 * i - 1) <> letter <> spaces
    end
  end
end